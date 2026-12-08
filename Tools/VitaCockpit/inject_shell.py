import re, sys, random
root = r"C:\Projects\TRP_New\Assets"
def guid(meta):
    return re.search(r"^guid: (\w+)", open(meta, encoding="utf-8").read(), re.M).group(1)
matg = guid(root + r"\Material\CockpitHeadliner.mat.meta")
for car, body in (("racer", "LAPD_Chassis"), ("police", "LAPD_Chassis")):
    p = root + r"\Resources\%s.prefab" % car
    t = open(p, encoding="utf-8").read()
    if "m_Name: CockpitShell" in t:
        print(car, "already has shell"); continue
    meshg = guid(root + r"\Mesh\Cockpit\%s_cockpit_shell.asset.meta" % car)
    docs = re.split(r"(?=^--- !u!)", t, flags=re.M)
    byid = {}
    for d in docs:
        m = re.match(r"--- !u!(\d+) &(-?\d+)", d)
        if m: byid[m.group(2)] = d
    gos = [k for k, d in byid.items() if d.startswith("--- !u!1 ") and ("m_Name: %s\n" % body) in d]
    assert len(gos) == 1, gos
    bgo = byid[gos[0]]
    layer = re.search(r"m_Layer: (\d+)", bgo).group(1)
    comps = re.findall(r"component: \{fileID: (-?\d+)\}", bgo)
    tr = [c for c in comps if byid[c].startswith("--- !u!4 ")][0]
    trdoc = byid[tr]
    used = set(byid)
    def nid(prefix):
        while True:
            v = prefix + str(random.randint(10**13, 10**14 - 1))
            if v not in used: used.add(v); return v
    g, tf, mf, mr = nid("1"), nid("4"), nid("33"), nid("23")
    nchild = len(re.findall(r"^  - \{fileID: -?\d+\}$", trdoc.split("m_Children:")[1].split("m_Father")[0], re.M))
    new = f"""--- !u!1 &{g}
GameObject:
  m_ObjectHideFlags: 0
  m_PrefabParentObject: {{fileID: 0}}
  m_PrefabInternal: {{fileID: 0}}
  serializedVersion: 5
  m_Component:
  - component: {{fileID: {tf}}}
  - component: {{fileID: {mf}}}
  - component: {{fileID: {mr}}}
  m_Layer: {layer}
  m_Name: CockpitShell
  m_TagString: Untagged
  m_Icon: {{fileID: 0}}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 0
--- !u!4 &{tf}
Transform:
  m_ObjectHideFlags: 0
  m_PrefabParentObject: {{fileID: 0}}
  m_PrefabInternal: {{fileID: 0}}
  m_GameObject: {{fileID: {g}}}
  m_LocalRotation: {{x: 0, y: 0, z: 0, w: 1}}
  m_LocalPosition: {{x: 0, y: 0, z: 0}}
  m_LocalScale: {{x: 1, y: 1, z: 1}}
  m_Children: []
  m_Father: {{fileID: {tr}}}
  m_RootOrder: {nchild}
  m_LocalEulerAnglesHint: {{x: 0, y: 0, z: 0}}
--- !u!33 &{mf}
MeshFilter:
  m_ObjectHideFlags: 0
  m_PrefabParentObject: {{fileID: 0}}
  m_PrefabInternal: {{fileID: 0}}
  m_GameObject: {{fileID: {g}}}
  m_Mesh: {{fileID: 4300000, guid: {meshg}, type: 2}}
--- !u!23 &{mr}
MeshRenderer:
  m_ObjectHideFlags: 0
  m_PrefabParentObject: {{fileID: 0}}
  m_PrefabInternal: {{fileID: 0}}
  m_GameObject: {{fileID: {g}}}
  m_Enabled: 1
  m_CastShadows: 0
  m_ReceiveShadows: 0
  m_DynamicOccludee: 1
  m_MotionVectors: 1
  m_LightProbeUsage: 0
  m_ReflectionProbeUsage: 0
  m_Materials:
  - {{fileID: 2100000, guid: {matg}, type: 2}}
  m_StaticBatchInfo:
    firstSubMesh: 0
    subMeshCount: 0
  m_StaticBatchRoot: {{fileID: 0}}
  m_ProbeAnchor: {{fileID: 0}}
  m_LightProbeVolumeOverride: {{fileID: 0}}
  m_ScaleInLightmap: 1
  m_PreserveUVs: 0
  m_IgnoreNormalsForChartDetection: 0
  m_ImportantGI: 0
  m_StitchLightmapSeams: 0
  m_SelectedEditorRenderState: 3
  m_MinimumChartSize: 4
  m_AutoUVMaxDistance: 0.5
  m_AutoUVMaxAngle: 89
  m_LightmapParameters: {{fileID: 0}}
  m_SortingLayerID: 0
  m_SortingLayer: 0
  m_SortingOrder: 0
"""
    if "m_Children: []" in trdoc.split("m_Father")[0]:
        trnew = trdoc.replace("m_Children: []", "m_Children:\n  - {fileID: %s}" % tf, 1)
    else:
        head, tail = trdoc.split("  m_Father:", 1)
        trnew = head.rstrip("\n") + "\n  - {fileID: %s}\n  m_Father:" % tf + tail
    t = t.replace(trdoc, trnew, 1)
    if not t.endswith("\n"): t += "\n"
    t += new
    open(p, "w", encoding="utf-8", newline="\n").write(t)
    print(car, "added CockpitShell under", body, "transform", tr, "rootOrder", nchild)
