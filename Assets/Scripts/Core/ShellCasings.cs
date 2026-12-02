using UnityEngine;

namespace Hunt.Core
{
    /// <summary>
    /// 진짜 탄피: 놋쇠 몸통·병목·테두리·뇌관이 있는 작은 모델이 총 옆으로 빙글 돌며 튀어나가
    /// 바닥에 '팅' 튕기고 몇 초 누워 있다가 사라진다. (물리 엔진 대신 직접 계산 — 가볍게)
    /// kind: 0 소총탄(병목), 1 권총탄(곧은 짧은 통), 2 산탄(붉은 플라스틱 + 놋쇠 밑동), 3 큰 소총탄(저격).
    /// </summary>
    public class ShellCasings : MonoBehaviour
    {
        const int Max = 28;
        static ShellCasings inst;
        static Mesh[] meshes;
        static Material brass, red, primer;

        class C
        {
            public Transform t; public Renderer r;
            public Vector3 v, spinAxis; public float spin, life, restY; public int bounces; public bool resting, plastic;
        }
        readonly C[] pool = new C[Max];
        int next;

        public static void Eject(Vector3 pos, Vector3 right, Vector3 up, int kind)
        {
            if (inst == null)
            {
                var go = new GameObject("ShellCasings");
                inst = go.AddComponent<ShellCasings>();
            }
            inst.Spawn(pos, right, up, kind);
        }

        void Spawn(Vector3 pos, Vector3 right, Vector3 up, int kind)
        {
            EnsureAssets();
            var c = pool[next];
            if (c == null)
            {
                c = new C();
                var g = new GameObject("Casing");
                g.layer = 2;
                g.transform.SetParent(transform, false);
                g.AddComponent<MeshFilter>();
                c.r = g.AddComponent<MeshRenderer>();
                c.r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                c.r.receiveShadows = false;
                c.t = g.transform;
                pool[next] = c;
            }
            next = (next + 1) % Max;

            kind = Mathf.Clamp(kind, 0, 3);
            c.t.GetComponent<MeshFilter>().sharedMesh = meshes[kind];
            c.r.sharedMaterials = kind == 2 ? new[] { red, brass, primer } : new[] { brass, brass, primer };
            c.plastic = kind == 2;
            c.t.gameObject.SetActive(true);
            c.t.position = pos;
            // 총열과 나란히 누운 채로 나와서 옆으로 굴러가듯 돈다
            Vector3 fwd = Vector3.Cross(right, up);
            c.t.rotation = Quaternion.LookRotation(fwd, up) * Quaternion.Euler(0, Random.Range(-15f, 15f), 0);
            float sp = kind == 2 ? 0.8f : 1f;
            c.v = (right * Random.Range(2.2f, 3.2f) + up * Random.Range(1.6f, 2.6f) - fwd * Random.Range(0.2f, 0.8f)) * sp + Random.insideUnitSphere * 0.3f;
            c.spinAxis = (up + Random.insideUnitSphere * 0.4f).normalized;
            c.spin = Random.Range(900f, 1600f) * (Random.value < 0.5f ? -1f : 1f);
            c.life = 0f; c.bounces = 0; c.resting = false;
            c.t.localScale = Vector3.one;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            for (int i = 0; i < Max; i++)
            {
                var c = pool[i];
                if (c == null || !c.t.gameObject.activeSelf) continue;
                c.life += dt;
                if (c.life > 7f)
                {
                    float k = Mathf.Clamp01((8f - c.life));
                    c.t.localScale = Vector3.one * k;
                    if (k <= 0f) { c.t.gameObject.SetActive(false); }
                    continue;
                }
                if (c.resting) continue;

                c.v += Physics.gravity * dt;
                Vector3 from = c.t.position, to = from + c.v * dt;
                c.t.Rotate(c.spinAxis, c.spin * dt, Space.World);
                if (Physics.Raycast(from, (to - from).normalized, out var hit, (to - from).magnitude + 0.01f, ~(1 << 2), QueryTriggerInteraction.Ignore)
                    && !(hit.collider is CharacterController))
                {
                    c.t.position = hit.point + hit.normal * 0.006f;
                    c.bounces++;
                    // 튕김: 법선 방향은 크게 줄고, 미끄러지는 방향은 조금 줄어든다
                    Vector3 n = hit.normal;
                    Vector3 vn = Vector3.Dot(c.v, n) * n, vt = c.v - vn;
                    float speed = c.v.magnitude;
                    c.v = -vn * (c.plastic ? 0.2f : 0.35f) + vt * 0.55f;
                    c.spin *= 0.45f;
                    if (c.bounces == 1 && speed > 1.2f)
                        SFX.PlayAt3D(SFX.CasingDrop(Random.Range(0, 3), c.plastic), hit.point, c.plastic ? 0.35f : 0.42f, Random.Range(0.92f, 1.1f));
                    if (c.v.magnitude < 0.5f || c.bounces >= 4)
                    {
                        c.resting = true;
                        // 바닥에 옆으로 눕는다
                        Vector3 side = Vector3.ProjectOnPlane(c.t.forward, n);
                        if (side.sqrMagnitude < 0.001f) side = Vector3.ProjectOnPlane(Random.onUnitSphere, n);
                        c.t.rotation = Quaternion.LookRotation(side.normalized, n);
                        float rad = c.plastic ? 0.0105f : 0.005f;
                        c.t.position = hit.point + n * rad;
                    }
                }
                else c.t.position = to;
            }
        }

        // ------------------------------------------------------------------ 모델 (회전체: 앞쪽 = +Z, 세로축 Z)
        static void EnsureAssets()
        {
            if (meshes != null) return;
            brass = new Material(Shader.Find("Standard"));
            brass.color = new Color(0.86f, 0.64f, 0.3f);
            brass.SetFloat("_Metallic", 0.92f);
            brass.SetFloat("_Glossiness", 0.78f);
            red = new Material(Shader.Find("Standard"));
            red.color = new Color(0.62f, 0.07f, 0.05f);
            red.SetFloat("_Metallic", 0f);
            red.SetFloat("_Glossiness", 0.55f);
            primer = new Material(Shader.Find("Standard"));
            primer.color = new Color(0.72f, 0.7f, 0.66f);
            primer.SetFloat("_Metallic", 0.95f);
            primer.SetFloat("_Glossiness", 0.6f);

            // 화면에서 잘 보이게 실제보다 1.35배
            const float S = 1.35f;
            meshes = new Mesh[4];
            // 소총탄 5.56: 길이 45mm, 지름 9.6mm, 병목 6.4mm
            meshes[0] = Lathe(S, new[]
            {
                new Vector2(0f, 0.0f), new Vector2(0.0048f, 0f), new Vector2(0.0048f, 0.0012f), new Vector2(0.0040f, 0.0016f), new Vector2(0.0040f, 0.0030f),
                new Vector2(0.0047f, 0.0036f), new Vector2(0.0046f, 0.034f), new Vector2(0.0032f, 0.039f), new Vector2(0.0032f, 0.0448f), new Vector2(0.0027f, 0.0450f),
            }, -1);
            // 권총탄 9mm: 길이 19mm, 지름 10mm
            meshes[1] = Lathe(S, new[]
            {
                new Vector2(0f, 0f), new Vector2(0.005f, 0f), new Vector2(0.005f, 0.0012f), new Vector2(0.0043f, 0.0017f), new Vector2(0.0043f, 0.003f),
                new Vector2(0.0049f, 0.0034f), new Vector2(0.0048f, 0.019f), new Vector2(0.0042f, 0.0192f),
            }, -1);
            // 산탄 12게이지: 놋쇠 밑동 16mm + 붉은 몸통 (길이 65mm, 지름 21mm)
            meshes[2] = Lathe(S, new[]
            {
                new Vector2(0f, 0f), new Vector2(0.0112f, 0f), new Vector2(0.0112f, 0.0015f), new Vector2(0.0105f, 0.002f), new Vector2(0.0106f, 0.016f),
                new Vector2(0.0104f, 0.0165f), new Vector2(0.0104f, 0.064f), new Vector2(0.0085f, 0.065f), new Vector2(0.004f, 0.0655f),
            }, 4);
            // 큰 소총탄 (.308): 길이 51mm, 지름 12mm
            meshes[3] = Lathe(S, new[]
            {
                new Vector2(0f, 0f), new Vector2(0.006f, 0f), new Vector2(0.006f, 0.0014f), new Vector2(0.0050f, 0.002f), new Vector2(0.0050f, 0.0036f),
                new Vector2(0.0059f, 0.0042f), new Vector2(0.0057f, 0.039f), new Vector2(0.0042f, 0.044f), new Vector2(0.0042f, 0.0508f), new Vector2(0.0037f, 0.051f),
            }, -1);
        }

        /// <summary>윤곽선(x=반지름, y=높이)을 돌려 만든 통. 0번 = 바닥 뇌관 원판(submesh 2), split 이후 = submesh 0, 그 앞 = submesh 1. 열린 입구는 안쪽 어둡게 보이지 않아도 됨.</summary>
        static Mesh Lathe(float scale, Vector2[] prof, int split)
        {
            const int seg = 14;
            var verts = new System.Collections.Generic.List<Vector3>();
            var norms = new System.Collections.Generic.List<Vector3>();
            var body = new System.Collections.Generic.List<int>();
            var basePart = new System.Collections.Generic.List<int>();
            var cap = new System.Collections.Generic.List<int>();
            float L = prof[prof.Length - 1].y;

            for (int p = 0; p < prof.Length - 1; p++)
            {
                Vector2 a = prof[p], b = prof[p + 1];
                Vector2 d = (b - a).normalized;
                Vector2 nn = new Vector2(d.y, -d.x); // 바깥쪽
                int start = verts.Count;
                for (int s = 0; s <= seg; s++)
                {
                    float ang = s * Mathf.PI * 2f / seg;
                    float cs = Mathf.Cos(ang), sn = Mathf.Sin(ang);
                    verts.Add(new Vector3(cs * a.x, sn * a.x, a.y - L * 0.5f) * scale);
                    verts.Add(new Vector3(cs * b.x, sn * b.x, b.y - L * 0.5f) * scale);
                    Vector3 n3 = new Vector3(cs * nn.x, sn * nn.x, nn.y).normalized;
                    norms.Add(n3); norms.Add(n3);
                }
                var list = p == 0 ? cap : (split > 0 && p >= split) ? body : basePart;
                if (split < 0 && p > 0) list = basePart;
                for (int s = 0; s < seg; s++)
                {
                    int i0 = start + s * 2;
                    // 바깥이 보이게 감는 방향
                    // 양면 (감는 방향 실수와 열린 입구 모두 안전하게)
                    list.Add(i0); list.Add(i0 + 2); list.Add(i0 + 1);
                    list.Add(i0 + 1); list.Add(i0 + 2); list.Add(i0 + 3);
                    list.Add(i0); list.Add(i0 + 1); list.Add(i0 + 2);
                    list.Add(i0 + 1); list.Add(i0 + 3); list.Add(i0 + 2);
                }
            }
            var m = new Mesh { name = "casing" };
            m.SetVertices(verts);
            m.SetNormals(norms);
            m.subMeshCount = 3;
            m.SetTriangles(body, 0);
            m.SetTriangles(basePart, 1);
            m.SetTriangles(cap, 2);
            m.RecalculateBounds();
            return m;
        }
    }
}
