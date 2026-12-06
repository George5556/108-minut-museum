import bpy
import math
import os
from mathutils import Vector

PROJECT = r"C:\Users\Letre\testing_shaba"
EXPORT_DIR = os.path.join(PROJECT, "Assets", "_Project", "Art", "Blender")
os.makedirs(EXPORT_DIR, exist_ok=True)


def ensure_collection(name, parent_name=None):
    col = bpy.data.collections.get(name)
    if col is None:
        col = bpy.data.collections.new(name)
        parent = bpy.data.collections.get(parent_name) if parent_name else None
        if parent:
            parent.children.link(col)
        else:
            bpy.context.scene.collection.children.link(col)
    return col


def move_to_collection(obj, col):
    for c in list(obj.users_collection):
        c.objects.unlink(obj)
    col.objects.link(obj)


def mat(name, color, metallic=0.0, roughness=0.5, emission=None, emission_strength=1.0):
    m = bpy.data.materials.get(name)
    if m:
        return m
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    bsdf = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    if emission:
        bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
        bsdf.inputs["Emission Strength"].default_value = emission_strength
    return m


def assign(obj, material):
    obj.data.materials.clear()
    obj.data.materials.append(material)


def smooth(obj):
    for p in obj.data.polygons:
        p.use_smooth = True


def add_sphere(name, radius, location, segments=32, rings=16, material=None, col=None):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, radius=radius, location=location)
    obj = bpy.context.object
    obj.name = name
    smooth(obj)
    if material:
        assign(obj, material)
    if col:
        move_to_collection(obj, col)
    return obj


def add_cylinder(name, radius, depth, location, rotation=(0, 0, 0), vertices=24, material=None, col=None, fill='NGON'):
    bpy.ops.mesh.primitive_cylinder_add(vertices=vertices, radius=radius, depth=depth, location=location, rotation=rotation, end_fill_type=fill)
    obj = bpy.context.object
    obj.name = name
    smooth(obj)
    if material:
        assign(obj, material)
    if col:
        move_to_collection(obj, col)
    return obj


def add_cone(name, radius1, radius2, depth, location, rotation=(0, 0, 0), vertices=24, material=None, col=None):
    bpy.ops.mesh.primitive_cone_add(vertices=vertices, radius1=radius1, radius2=radius2, depth=depth, location=location, rotation=rotation)
    obj = bpy.context.object
    obj.name = name
    smooth(obj)
    if material:
        assign(obj, material)
    if col:
        move_to_collection(obj, col)
    return obj


def add_torus(name, major, minor, location, rotation=(0, 0, 0), major_segments=32, minor_segments=8, material=None, col=None):
    bpy.ops.mesh.primitive_torus_add(major_radius=major, minor_radius=minor, major_segments=major_segments, minor_segments=minor_segments, location=location, rotation=rotation)
    obj = bpy.context.object
    obj.name = name
    smooth(obj)
    if material:
        assign(obj, material)
    if col:
        move_to_collection(obj, col)
    return obj


def add_cube(name, size, location, rotation=(0, 0, 0), material=None, col=None):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=location, rotation=rotation)
    obj = bpy.context.object
    obj.name = name
    obj.scale = (size[0], size[1], size[2])
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if material:
        assign(obj, material)
    if col:
        move_to_collection(obj, col)
    return obj


def add_empty(name, location=(0, 0, 0), rotation=(0, 0, 0), col=None, parent=None):
    obj = bpy.data.objects.new(name, None)
    obj.empty_display_type = 'PLAIN_AXES'
    obj.location = location
    obj.rotation_euler = rotation
    if col:
        col.objects.link(obj)
    else:
        bpy.context.scene.collection.objects.link(obj)
    if parent:
        obj.parent = parent
    return obj


def parent_keep(obj, parent):
    obj.parent = parent
    obj.matrix_parent_inverse = parent.matrix_world.inverted()


def export_collection(collection_name, filepath, root=None):
    col = bpy.data.collections.get(collection_name)
    if col is None:
        raise ValueError("Collection not found: " + collection_name)
    bpy.ops.object.select_all(action='DESELECT')
    objs = list(col.all_objects)
    if root and root.name not in [o.name for o in objs]:
        objs.append(root)
    for obj in objs:
        obj.select_set(True)
    if objs:
        bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(
        filepath=filepath,
        use_selection=True,
        apply_unit_scale=True,
        apply_scale_options='FBX_SCALE_NONE',
        object_types={'MESH', 'EMPTY'},
        mesh_smooth_type='FACE',
        use_mesh_modifiers=True,
        add_leaf_bones=False,
        bake_anim=False,
        axis_forward='-Z',
        axis_up='Y',
    )
    print("EXPORTED", filepath)


def clear_collection(name):
    col = bpy.data.collections.get(name)
    if not col:
        return
    for obj in list(col.all_objects):
        bpy.data.objects.remove(obj, do_unlink=True)


def make_vostok():
    col = ensure_collection("20_EXHIBITS", "20_EXHIBITS")
    asset = ensure_collection("Vostok", "20_EXHIBITS")
    clear_collection("Vostok")

    heat = mat("MAT_Vostok_HeatShield", (0.10, 0.095, 0.085), 0.15, 0.92)
    metal = mat("MAT_Vostok_Metal", (0.55, 0.57, 0.54), 0.9, 0.32)
    interior = mat("MAT_Vostok_Interior", (0.72, 0.68, 0.58), 0.05, 0.8)
    dark = mat("MAT_Vostok_Dark", (0.035, 0.035, 0.04), 0.3, 0.6)
    glass = mat("MAT_Vostok_Glass", (0.08, 0.25, 0.35), 0.2, 0.08)
    red = mat("MAT_Vostok_Red", (0.65, 0.035, 0.02), 0.1, 0.45, (0.65, 0.02, 0.01), 2.0)
    gold = mat("MAT_Vostok_Gold", (0.8, 0.55, 0.16), 0.9, 0.3)

    root = add_empty("Vostok_Root", (0, 0, 0), col=asset)

    # Main spherical descent module, 2.3 m diameter, bottom at z=0.
    body = add_sphere("SM_Vostok_Body", 1.15, (0, 0, 1.15), 40, 24, heat, asset)

    # Cut the hatch opening on the front (-Y).
    bpy.ops.mesh.primitive_cylinder_add(vertices=32, radius=0.42, depth=1.4, location=(0, -1.1, 1.15), rotation=(math.pi / 2, 0, 0))
    cutter = bpy.context.object
    cutter.name = "CUT_Hatch"
    move_to_collection(cutter, asset)
    boo = body.modifiers.new("HatchOpening", 'BOOLEAN')
    boo.operation = 'DIFFERENCE'
    boo.object = cutter
    boo.solver = 'EXACT'
    bpy.context.view_layer.objects.active = body
    body.select_set(True)
    bpy.ops.object.modifier_apply(modifier=boo.name)
    bpy.data.objects.remove(cutter, do_unlink=True)

    # Equatorial structural band.
    ring = add_torus("SM_Vostok_EquatorRing", 1.15, 0.045, (0, 0, 1.15), (0, 0, 0), 48, 8, metal, asset)

    # Hatch opening trim.
    trim = add_torus("SM_Vostok_HatchTrim", 0.43, 0.035, (0, -1.12, 1.15), (math.pi / 2, 0, 0), 40, 8, metal, asset)

    # Interior: open cylinder with inward-facing walls, a back wall, seat and panel.
    inner = add_cylinder("SM_Vostok_Interior", 0.88, 1.6, (0, -0.25, 1.15), (math.pi / 2, 0, 0), 32, interior, asset, 'NOTHING')
    bpy.context.view_layer.objects.active = inner
    inner.select_set(True)
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.mesh.flip_normals()
    bpy.ops.object.mode_set(mode='OBJECT')

    back = add_cylinder("SM_Vostok_BackWall", 0.88, 0.06, (0, 0.53, 1.15), (math.pi / 2, 0, 0), 32, dark, asset)

    # Seat and instrument panel inside.
    seat = add_cube("SM_Vostok_Seat", (0.55, 0.5, 0.12), (0, 0.08, 0.82), (0.15, 0, 0), dark, asset)
    seat_back = add_cube("SM_Vostok_SeatBack", (0.55, 0.12, 0.55), (0, 0.34, 1.05), (-0.2, 0, 0), dark, asset)
    panel = add_cube("SM_Vostok_Panel", (0.55, 0.08, 0.34), (-0.35, 0.38, 1.3), (0, 0, 0.1), metal, asset)
    # Panel face plate.
    add_cube("SM_Vostok_PanelFace", (0.46, 0.02, 0.25), (-0.35, 0.33, 1.3), (0, 0, 0.1), dark, asset)

    # Red interior button (interactive in Unity).
    add_cylinder("INT_Vostok_Button", 0.045, 0.05, (-0.35, 0.30, 1.25), (math.pi / 2, 0, 0), 16, red, asset)
    add_cylinder("SM_Vostok_ButtonBase", 0.075, 0.02, (-0.35, 0.315, 1.25), (math.pi / 2, 0, 0), 16, metal, asset)

    # Three portholes with metal trim and glass.
    portholes = [
        (0.58, -0.99, 1.55, 0.52),
        (-0.58, -0.99, 1.55, -0.52),
        (0.0, -1.09, 0.52, 0.0),
    ]
    for i, (x, y, z, tilt) in enumerate(portholes):
        n = Vector((x, y, z - 1.15)).normalized()
        rot_x = math.atan2(-n.z, -n.y)
        rot_z = math.atan2(n.x, -n.y)
        add_torus("SM_Vostok_PortholeTrim_%d" % i, 0.18, 0.03, (x, y, z), (rot_x, 0, rot_z), 24, 6, metal, asset)
        add_cylinder("SM_Vostok_PortholeGlass_%d" % i, 0.16, 0.02, (x, y, z), (rot_x, 0, rot_z), 24, glass, asset)

    # Pyro bolts around the hatch.
    for i in range(8):
        a = i * math.pi / 4
        add_cylinder("SM_Vostok_PyroBolt_%d" % i, 0.035, 0.12, (0.52 * math.cos(a), -1.12, 1.15 + 0.52 * math.sin(a)), (math.pi / 2, 0, 0), 10, gold, asset)

    # Antennas.
    add_cylinder("SM_Vostok_Antenna_1", 0.018, 0.9, (0.65, 0.45, 2.25), (0.3, 0.2, 0.3), 8, metal, asset)
    add_cylinder("SM_Vostok_Antenna_2", 0.018, 0.7, (-0.55, 0.55, 2.05), (-0.25, 0.2, -0.4), 8, metal, asset)
    add_sphere("SM_Vostok_AntennaTip", 0.05, (0.77, 0.53, 2.66), 12, 8, metal, asset)

    # Hatch pivot at the right edge and the hatch itself.
    pivot = add_empty("PIV_Vostok_Hatch", (0.42, -1.15, 1.15), col=asset)
    hatch = add_cylinder("SM_Vostok_Hatch", 0.42, 0.09, (0, -1.19, 1.15), (math.pi / 2, 0, 0), 32, heat, asset)
    hatch.parent = pivot
    hatch.matrix_parent_inverse = pivot.matrix_world.inverted()
    # Hatch handle.
    handle = add_cube("SM_Vostok_HatchHandle", (0.22, 0.05, 0.05), (0, -1.25, 1.15), (0, 0, 0), metal, asset)
    handle.parent = pivot
    handle.matrix_parent_inverse = pivot.matrix_world.inverted()

    # Parent top-level objects to root (except pivot children, which are already parented).
    for obj in list(asset.all_objects):
        if obj.parent is None and obj != root:
            obj.parent = root

    export_collection("Vostok", os.path.join(EXPORT_DIR, "SM_Vostok.fbx"), root)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(PROJECT, "Blender", "MuseumAssets.blend"))
    print("VOSTOK_DONE")


def make_engine():
    ensure_collection("20_EXHIBITS", "20_EXHIBITS")
    asset = ensure_collection("Engine", "20_EXHIBITS")
    clear_collection("Engine")

    steel = mat("MAT_Engine_Steel", (0.42, 0.44, 0.46), 0.85, 0.35)
    dark = mat("MAT_Engine_Dark", (0.09, 0.09, 0.10), 0.6, 0.45)
    copper = mat("MAT_Engine_Copper", (0.55, 0.24, 0.08), 0.9, 0.3)
    silver = mat("MAT_Engine_Silver", (0.72, 0.74, 0.76), 0.95, 0.2)
    orange = mat("MAT_Engine_Orange", (0.75, 0.25, 0.03), 0.4, 0.5)
    red = mat("MAT_Engine_Red", (0.7, 0.03, 0.02), 0.2, 0.4, (0.8, 0.03, 0.01), 2.0)

    root = add_empty("Engine_Root", (0, 0, 0), col=asset)

    # Central turbopump and combustion manifold.
    add_cylinder("SM_Engine_Turbopump", 0.34, 1.0, (0, 0, 1.35), (0, 0, 0), 32, silver, asset)
    add_sphere("SM_Engine_TurbopumpCap", 0.36, (0, 0, 1.9), 24, 12, steel, asset)
    add_cylinder("SM_Engine_Manifold", 1.0, 0.35, (0, 0, 1.0), (0, 0, 0), 40, steel, asset)
    add_cylinder("SM_Engine_Mount", 1.2, 0.2, (0, 0, 0.15), (0, 0, 0), 40, dark, asset)
    add_torus("SM_Engine_MountRing", 1.15, 0.08, (0, 0, 0.3), (0, 0, 0), 48, 8, steel, asset)

    # Four chambers + nozzles around the center.
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2
        x = 0.78 * math.cos(a)
        y = 0.78 * math.sin(a)
        add_cylinder("SM_Engine_Chamber_%d" % i, 0.22, 0.8, (x, y, 0.95), (0, 0, 0), 24, copper, asset)
        add_cone("SM_Engine_Nozzle_%d" % i, 0.24, 0.62, 1.0, (x * 1.15, y * 1.15, 0.42), (0, 0, 0), 32, dark, asset)
        add_torus("SM_Engine_NozzleRing_%d" % i, 0.6, 0.035, (x * 1.15, y * 1.15, -0.03), (0, 0, 0), 32, 6, copper, asset)
        # Feed pipe from pump to chamber.
        add_cylinder("SM_Engine_Pipe_%d" % i, 0.055, 0.75, (x * 0.45, y * 0.45, 1.45), (0.5, 0, a + math.pi / 2), 12, silver, asset)

    # Turbine exhaust and heat exchanger details.
    add_cylinder("SM_Engine_Exhaust", 0.12, 0.9, (0.0, 0.0, 2.2), (0.2, 0, 0), 16, dark, asset)
    add_torus("SM_Engine_HeatRing", 0.55, 0.045, (0, 0, 1.65), (0, 0, 0), 32, 6, copper, asset)

    # Valve wheel on a side bracket, interactive in Unity.
    add_cube("SM_Engine_ValveBracket", (0.12, 0.5, 0.12), (1.35, 0, 1.3), (0, 0, 0), dark, asset)
    add_cylinder("PIV_Engine_Valve", 0.06, 0.12, (1.55, 0, 1.3), (0, math.pi / 2, 0), 12, silver, asset)
    wheel = add_torus("INT_Engine_ValveWheel", 0.28, 0.035, (1.62, 0, 1.3), (0, math.pi / 2, 0), 32, 6, red, asset)
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2
        add_cube("SM_Engine_ValveSpoke_%d" % i, (0.28, 0.03, 0.03), (1.62, 0.14 * math.cos(a), 1.3 + 0.14 * math.sin(a)), (a, 0, 0), red, asset)

    # Control panel with ignition button.
    add_cube("SM_Engine_ControlPanel", (0.55, 0.08, 0.5), (1.3, -0.55, 1.6), (0.2, 0, -0.2), dark, asset)
    add_cube("SM_Engine_ControlFace", (0.45, 0.02, 0.36), (1.3, -0.60, 1.6), (0.2, 0, -0.2), steel, asset)
    add_cylinder("INT_Engine_IgnitionButton", 0.07, 0.04, (1.3, -0.63, 1.63), (math.pi / 2, 0, 0), 16, red, asset)
    add_cylinder("SM_Engine_Gauge_1", 0.08, 0.02, (1.15, -0.62, 1.75), (math.pi / 2, 0, 0), 16, silver, asset)
    add_cylinder("SM_Engine_Gauge_2", 0.08, 0.02, (1.45, -0.62, 1.75), (math.pi / 2, 0, 0), 16, silver, asset)

    # Pipes from the valve into the manifold.
    add_cylinder("SM_Engine_ValvePipe", 0.07, 0.9, (1.55, 0, 1.0), (0, math.pi / 2, 0), 12, copper, asset)

    for obj in list(asset.all_objects):
        if obj.parent is None and obj != root:
            obj.parent = root

    export_collection("Engine", os.path.join(EXPORT_DIR, "SM_RD0124_Engine.fbx"), root)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(PROJECT, "Blender", "MuseumAssets.blend"))
    print("ENGINE_DONE")


def make_lunokhod():
    ensure_collection("20_EXHIBITS", "20_EXHIBITS")
    asset = ensure_collection("Lunokhod", "20_EXHIBITS")
    clear_collection("Lunokhod")

    metal = mat("MAT_Luna_Metal", (0.55, 0.56, 0.57), 0.85, 0.4)
    dark = mat("MAT_Luna_Dark", (0.08, 0.08, 0.09), 0.6, 0.55)
    solar = mat("MAT_Luna_Solar", (0.015, 0.05, 0.18), 0.4, 0.25, (0.01, 0.03, 0.12), 0.5)
    gold = mat("MAT_Luna_Gold", (0.8, 0.55, 0.15), 0.9, 0.3)
    lens = mat("MAT_Luna_Lens", (0.03, 0.12, 0.14), 0.2, 0.1)
    red = mat("MAT_Luna_Red", (0.6, 0.03, 0.02), 0.2, 0.4, (0.5, 0.02, 0.01), 1.5)

    root = add_empty("Lunokhod_Root", (0, 0, 0), col=asset)

    # Main sealed body, roughly 2.2 x 1.5 x 0.7 m, on 8 wheels.
    body = add_cube("SM_Lunokhod_Body", (2.2, 1.5, 0.55), (0, 0, 0.62), (0, 0, 0), metal, asset)
    # Rounded top cover (use a cylinder scaled).
    cover = add_cylinder("SM_Lunokhod_Cover", 0.75, 2.15, (0, 0, 0.78), (0, math.pi / 2, 0), 24, metal, asset)
    cover.scale = (1.0, 1.0, 0.45)
    bpy.context.view_layer.objects.active = cover
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)

    # Solar panel lid, open, hinged at the back.
    panel = add_cube("SM_Lunokhod_SolarPanel", (2.1, 1.4, 0.06), (0, 0.15, 1.65), (-0.9, 0, 0), solar, asset)
    add_torus("SM_Lunokhod_SolarFrame", 0.7, 0.03, (0, 0.15, 1.65), (math.pi / 2 - 0.9, 0, 0), 32, 6, gold, asset)
    add_cube("SM_Lunokhod_PanelHinge", (0.15, 1.3, 0.1), (0, 0.8, 1.3), (0, 0, 0), dark, asset)

    # Eight wheels, four per side.
    for side in (-1, 1):
        for i in range(4):
            x = -0.85 + i * 0.57
            y = side * 0.92
            wheel = add_cylinder("SM_Lunokhod_Wheel_%d_%d" % (side, i), 0.255, 0.2, (x, y, 0.28), (math.pi / 2, 0, 0), 24, dark, asset)
            add_torus("SM_Lunokhod_WheelTrim_%d_%d" % (side, i), 0.24, 0.018, (x, y + side * 0.105, 0.28), (math.pi / 2, 0, 0), 24, 5, metal, asset)
            # Suspension arm.
            add_cylinder("SM_Lunokhod_Arm_%d_%d" % (side, i), 0.035, 0.5, (x, y * 0.7, 0.45), (0.5, 0, 0), 8, metal, asset)

    # Antennas and sensors.
    add_cylinder("SM_Lunokhod_Antenna_1", 0.02, 1.4, (0.7, -0.5, 1.7), (0.2, 0.15, -0.2), 8, metal, asset)
    add_cylinder("SM_Lunokhod_Antenna_2", 0.02, 1.2, (-0.7, -0.5, 1.6), (-0.2, 0.1, 0.2), 8, metal, asset)
    add_cylinder("SM_Lunokhod_Antenna_3", 0.02, 1.6, (0, 0.5, 1.8), (0.15, 0, 0), 8, metal, asset)
    add_sphere("SM_Lunokhod_AntennaTip", 0.06, (0.85, -0.55, 2.35), 12, 8, gold, asset)

    # Camera/laser head.
    add_sphere("SM_Lunokhod_CameraHead", 0.2, (0.75, -0.78, 0.95), 20, 12, metal, asset)
    add_cylinder("SM_Lunokhod_CameraLens", 0.08, 0.08, (0.9, -0.82, 0.95), (0, math.pi / 2, 0), 16, lens, asset)
    add_cylinder("SM_Lunokhod_Laser", 0.07, 0.12, (-0.75, -0.8, 0.95), (0, math.pi / 2, 0), 12, gold, asset)

    # Sample scoop at the front.
    add_cube("SM_Lunokhod_ScoopArm", (0.12, 0.9, 0.1), (0, -1.0, 0.4), (0.2, 0, 0), metal, asset)
    add_cube("SM_Lunokhod_Scoop", (0.35, 0.3, 0.12), (0, -1.45, 0.28), (0.2, 0, 0), gold, asset)

    # Two red marker lights.
    add_sphere("SM_Lunokhod_Light_1", 0.05, (0.9, 0.75, 0.9), 12, 8, red, asset)
    add_sphere("SM_Lunokhod_Light_2", 0.05, (-0.9, 0.75, 0.9), 12, 8, red, asset)

    for obj in list(asset.all_objects):
        if obj.parent is None and obj != root:
            obj.parent = root

    export_collection("Lunokhod", os.path.join(EXPORT_DIR, "SM_Lunokhod_1.fbx"), root)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(PROJECT, "Blender", "MuseumAssets.blend"))
    print("LUNOKHOD_DONE")


def make_guide():
    ensure_collection("30_GUIDE", "30_GUIDE")
    asset = ensure_collection("Guide", "30_GUIDE")
    clear_collection("Guide")

    white = mat("MAT_Guide_White", (0.9, 0.97, 1.0), 0.1, 0.22, (0.25, 0.7, 0.85), 3.5)
    cyan = mat("MAT_Guide_Cyan", (0.02, 0.55, 0.7), 0.1, 0.2, (0.02, 0.65, 0.9), 4.0)
    dark = mat("MAT_Guide_Dark", (0.02, 0.04, 0.06), 0.4, 0.3)
    gold = mat("MAT_Guide_Gold", (0.8, 0.55, 0.15), 0.9, 0.25)

    root = add_empty("Guide_Root", (0, 0, 0), col=asset)

    # Floating holographic navigator "Искра".
    add_sphere("SM_Guide_Head", 0.22, (0, 0, 1.82), 24, 16, white, asset)
    add_sphere("SM_Guide_Face", 0.15, (0, -0.15, 1.82), 20, 12, cyan, asset)
    add_torus("SM_Guide_Halo", 0.26, 0.025, (0, 0, 1.82), (0.35, 0, 0), 32, 6, cyan, asset)
    add_cone("SM_Guide_Body", 0.22, 0.1, 0.85, (0, 0, 1.18), (0, 0, 0), 24, white, asset)
    add_torus("SM_Guide_Collar", 0.18, 0.025, (0, 0, 1.52), (0, 0, 0), 24, 6, cyan, asset)
    add_sphere("SM_Guide_Core", 0.1, (0, -0.16, 1.24), 16, 10, cyan, asset)
    # Floating arms and hands.
    for side in (-1, 1):
        add_cylinder("SM_Guide_Arm_%d" % side, 0.038, 0.48, (side * 0.28, 0, 1.36), (0, side * 0.6, 0), 12, white, asset)
        add_sphere("SM_Guide_Hand_%d" % side, 0.075, (side * 0.48, -0.05, 1.12), 12, 8, cyan, asset)
    # Floating base ring.
    add_torus("SM_Guide_BaseRing", 0.3, 0.02, (0, 0, 0.22), (0, 0, 0), 40, 6, cyan, asset)
    add_torus("SM_Guide_BaseRing2", 0.2, 0.016, (0, 0, 0.38), (0, 0, 0), 32, 5, gold, asset)

    for obj in list(asset.all_objects):
        if obj.parent is None and obj != root:
            obj.parent = root

    export_collection("Guide", os.path.join(EXPORT_DIR, "SM_Guide_Iskra.fbx"), root)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(PROJECT, "Blender", "MuseumAssets.blend"))
    print("GUIDE_DONE")


def make_rd0109():
    ensure_collection("20_EXHIBITS", "20_EXHIBITS")
    asset = ensure_collection("RD0109", "20_EXHIBITS")
    clear_collection("RD0109")

    steel = mat("MAT_RD_Steel", (0.43, 0.45, 0.47), 0.88, 0.32)
    dark = mat("MAT_RD_Dark", (0.07, 0.075, 0.08), 0.55, 0.5)
    copper = mat("MAT_RD_Copper", (0.56, 0.24, 0.08), 0.9, 0.28)
    silver = mat("MAT_RD_Silver", (0.74, 0.76, 0.78), 0.95, 0.18)
    red = mat("MAT_RD_Red", (0.7, 0.025, 0.015), 0.2, 0.4, (0.8, 0.02, 0.01), 2.0)
    gold = mat("MAT_RD_Gold", (0.8, 0.55, 0.16), 0.9, 0.3)

    root = add_empty("RD0109_Root", (0, 0, 0), col=asset)

    # Main nozzle and combustion chamber, total height ~1.55 m.
    add_cone("SM_RD0109_Nozzle", 0.36, 0.21, 0.72, (0, 0, 0.36), (0, 0, 0), 32, dark, asset)
    add_torus("SM_RD0109_NozzleLip", 0.355, 0.028, (0, 0, 0.02), (0, 0, 0), 40, 6, copper, asset)
    add_cylinder("SM_RD0109_Throat", 0.21, 0.16, (0, 0, 0.8), (0, 0, 0), 32, copper, asset)
    add_cylinder("SM_RD0109_Chamber", 0.20, 0.38, (0, 0, 1.04), (0, 0, 0), 32, steel, asset)
    add_cylinder("SM_RD0109_Injector", 0.25, 0.1, (0, 0, 1.28), (0, 0, 0), 32, silver, asset)
    add_sphere("SM_RD0109_Dome", 0.24, (0, 0, 1.33), 24, 12, silver, asset)

    # Turbopump and gas generator.
    add_cylinder("SM_RD0109_Turbopump", 0.15, 0.46, (0, 0, 1.53), (0, 0, 0), 24, silver, asset)
    add_sphere("SM_RD0109_PumpCap", 0.17, (0, 0, 1.77), 20, 12, steel, asset)
    add_sphere("SM_RD0109_GasGenerator", 0.13, (0.28, 0.0, 1.38), 20, 12, copper, asset)
    add_torus("SM_RD0109_PumpBrace", 0.25, 0.035, (0, 0, 1.58), (0, 0, 0), 24, 6, dark, asset)

    # Frame ring and four struts.
    add_torus("SM_RD0109_FrameRing", 0.44, 0.035, (0, 0, 1.12), (0, 0, 0), 40, 6, dark, asset)
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2
        add_cylinder("SM_RD0109_Strut_%d" % i, 0.035, 0.9, (0.22 * math.cos(a), 0.22 * math.sin(a), 0.7), (0, 0.25 * math.cos(a), -0.25 * math.sin(a)), 8, dark, asset)

    # Four vernier nozzles.
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2
        x = 0.36 * math.cos(a)
        y = 0.36 * math.sin(a)
        add_cone("SM_RD0109_Vernier_%d" % i, 0.075, 0.045, 0.28, (x, y, 0.62), (0.35 * math.sin(a), -0.35 * math.cos(a), 0), 16, dark, asset)
        add_cylinder("SM_RD0109_VernierPipe_%d" % i, 0.022, 0.42, (x * 0.8, y * 0.8, 0.9), (0.2 * math.sin(a), -0.2 * math.cos(a), 0), 8, silver, asset)

    # Feed lines from pump to injector and gas generator.
    add_cylinder("SM_RD0109_MainFeed", 0.045, 0.55, (0.14, 0.06, 1.4), (0.1, 0.2, 0.2), 12, silver, asset)
    add_cylinder("SM_RD0109_GGFeed", 0.035, 0.4, (0.22, 0.02, 1.25), (0.1, 0.4, 0.1), 12, silver, asset)
    add_cylinder("SM_RD0109_GGExhaust", 0.05, 0.35, (0.32, 0.0, 1.15), (0.25, 0.35, 0), 12, copper, asset)

    # Valve wheel on the side (interactive in Unity).
    add_cube("SM_RD0109_ValveBracket", (0.08, 0.32, 0.08), (0.48, 0.0, 1.2), (0, 0, 0), dark, asset)
    add_cylinder("PIV_RD0109_Valve", 0.045, 0.12, (0.56, 0, 1.2), (0, math.pi / 2, 0), 12, silver, asset)
    add_torus("INT_RD0109_ValveWheel", 0.2, 0.03, (0.62, 0, 1.2), (0, math.pi / 2, 0), 28, 6, red, asset)
    for i in range(3):
        a = i * math.pi / 3
        add_cube("SM_RD0109_ValveSpoke_%d" % i, (0.2, 0.028, 0.028), (0.62, 0.1 * math.cos(a), 1.2 + 0.1 * math.sin(a)), (a, 0, 0), red, asset)

    # Small control box and ignition button.
    add_cube("SM_RD0109_ControlBox", (0.32, 0.2, 0.24), (0.55, -0.25, 1.35), (0, 0, 0), dark, asset)
    add_cube("SM_RD0109_ControlFace", (0.26, 0.02, 0.18), (0.55, -0.36, 1.35), (0, 0, 0), steel, asset)
    add_cylinder("INT_RD0109_IgnitionButton", 0.045, 0.035, (0.55, -0.38, 1.35), (math.pi / 2, 0, 0), 16, red, asset)
    add_cylinder("SM_RD0109_Gauge", 0.065, 0.02, (0.44, -0.39, 1.35), (math.pi / 2, 0, 0), 16, silver, asset)

    for obj in list(asset.all_objects):
        if obj.parent is None and obj != root:
            obj.parent = root

    export_collection("RD0109", os.path.join(EXPORT_DIR, "SM_RD0109_Engine.fbx"), root)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(PROJECT, "Blender", "MuseumAssets.blend"))
    print("RD0109_DONE")


def make_sk1():
    ensure_collection("20_EXHIBITS", "20_EXHIBITS")
    asset = ensure_collection("SK1", "20_EXHIBITS")
    clear_collection("SK1")

    orange = mat("MAT_SK1_Orange", (0.75, 0.26, 0.03), 0.05, 0.7)
    orange_dark = mat("MAT_SK1_OrangeDark", (0.45, 0.12, 0.015), 0.1, 0.8)
    dark = mat("MAT_SK1_Dark", (0.055, 0.06, 0.065), 0.2, 0.7)
    white = mat("MAT_SK1_White", (0.82, 0.84, 0.82), 0.1, 0.45)
    rubber = mat("MAT_SK1_Rubber", (0.04, 0.045, 0.05), 0.1, 0.75)
    glass = mat("MAT_SK1_Glass", (0.03, 0.12, 0.16), 0.3, 0.08)
    metal = mat("MAT_SK1_Metal", (0.55, 0.57, 0.58), 0.9, 0.3)
    red = mat("MAT_SK1_Red", (0.65, 0.02, 0.015), 0.1, 0.4, (0.8, 0.02, 0.01), 2.0)
    gold = mat("MAT_SK1_Gold", (0.8, 0.55, 0.16), 0.9, 0.3)

    root = add_empty("SK1_Root", (0, 0, 0), col=asset)

    # Low display platform and service stand.
    add_cylinder("SM_SK1_Platform", 0.72, 0.1, (0, 0, 0.05), (0, 0, 0), 40, dark, asset)
    add_torus("SM_SK1_PlatformRing", 0.7, 0.02, (0, 0, 0.11), (0, 0, 0), 40, 6, metal, asset)
    add_cylinder("SM_SK1_StandPost", 0.06, 1.15, (0.72, 0.2, 0.67), (0, 0, 0), 12, metal, asset)
    add_cube("SM_SK1_StandArm", (0.5, 0.08, 0.08), (0.5, 0.2, 1.18), (0, 0, 0), metal, asset)
    add_cylinder("SM_SK1_Socket", 0.09, 0.12, (0.26, 0.2, 1.18), (math.pi / 2, 0, 0), 20, gold, asset)
    add_torus("SM_SK1_PressureKnob", 0.11, 0.025, (0.72, 0.2, 1.05), (0, math.pi / 2, 0), 24, 5, red, asset)

    # Boots, legs and torso.
    for side in (-1, 1):
        add_cube("SM_SK1_Boot_%d" % side, (0.22, 0.38, 0.16), (side * 0.18, -0.04, 0.2), (0, 0, 0), rubber, asset)
        add_cone("SM_SK1_Leg_%d" % side, 0.11, 0.15, 0.62, (side * 0.18, 0, 0.55), (0, 0, 0), 20, orange, asset)
        add_torus("SM_SK1_Knee_%d" % side, 0.13, 0.025, (side * 0.18, -0.02, 0.72), (0, 0, 0), 20, 5, orange_dark, asset)
    add_cylinder("SM_SK1_Torso", 0.3, 0.55, (0, 0, 1.15), (0, 0, 0), 28, orange, asset)
    add_sphere("SM_SK1_Chest", 0.32, (0, 0, 1.38), 24, 14, orange, asset)
    add_torus("SM_SK1_Waist", 0.31, 0.03, (0, 0, 0.92), (0, 0, 0), 28, 6, orange_dark, asset)
    add_torus("SM_SK1_ChestRing", 0.2, 0.028, (0, -0.26, 1.35), (math.pi / 2, 0, 0), 28, 6, metal, asset)

    # Arms and gloves.
    for side in (-1, 1):
        add_cylinder("SM_SK1_Arm_%d" % side, 0.09, 0.52, (side * 0.38, 0, 1.16), (0, side * 0.5, 0), 16, orange, asset)
        add_sphere("SM_SK1_Glove_%d" % side, 0.105, (side * 0.5, -0.02, 0.9), 16, 10, white, asset)

    # Helmet and visor.
    add_sphere("SM_SK1_Helmet", 0.25, (0, 0, 1.72), 28, 18, white, asset)
    add_torus("SM_SK1_HelmetRing", 0.23, 0.035, (0, 0, 1.55), (0, 0, 0), 28, 6, metal, asset)
    visor_pivot = add_empty("PIV_SK1_Visor", (0, 0, 1.92), col=asset)
    visor = add_sphere("INT_SK1_Visor", 0.2, (0, -0.12, 1.72), 24, 14, glass, asset)
    visor.scale = (1.0, 0.55, 0.85)
    bpy.context.view_layer.objects.active = visor
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    visor.parent = visor_pivot
    visor.matrix_parent_inverse = visor_pivot.matrix_world.inverted()

    # Red CCCP plate on the helmet.
    add_cube("SM_SK1_CCCP", (0.18, 0.02, 0.055), (0, -0.235, 1.84), (0, 0, 0), red, asset)
    add_cube("SM_SK1_CCCP_White", (0.14, 0.005, 0.03), (0, -0.247, 1.84), (0, 0, 0), white, asset)

    # Chest gauge with needle.
    add_cylinder("SM_SK1_GaugeBody", 0.09, 0.035, (0.18, -0.27, 1.24), (math.pi / 2, 0, 0), 20, metal, asset)
    add_cylinder("SM_SK1_GaugeFace", 0.075, 0.01, (0.18, -0.29, 1.24), (math.pi / 2, 0, 0), 20, white, asset)
    add_cube("SM_SK1_GaugeNeedle", (0.006, 0.005, 0.06), (0.18, -0.30, 1.25), (0, 0.5, 0), red, asset)

    # Flexible air hose from chest socket to stand socket, as a bevelled curve.
    curve = bpy.data.curves.new("SM_SK1_HoseCurve", 'CURVE')
    curve.dimensions = '3D'
    curve.bevel_depth = 0.025
    curve.bevel_resolution = 3
    spline = curve.splines.new('BEZIER')
    spline.bezier_points.add(3)
    pts = [
        (0.22, -0.28, 1.2),
        (0.4, -0.35, 1.1),
        (0.45, -0.1, 1.05),
        (0.3, 0.14, 1.18),
    ]
    for bp, p in zip(spline.bezier_points, pts):
        bp.co = p
    hose = bpy.data.objects.new("INT_SK1_Hose", curve)
    asset.objects.link(hose)
    assign(hose, rubber)
    # Convert the curve to a mesh so Unity imports it.
    bpy.context.view_layer.objects.active = hose
    hose.select_set(True)
    bpy.ops.object.convert(target='MESH')
    bpy.ops.object.shade_smooth()

    # Small chest box.
    add_cube("SM_SK1_ChestBox", (0.18, 0.1, 0.16), (-0.18, -0.25, 1.2), (0, 0, 0), orange_dark, asset)

    for obj in list(asset.all_objects):
        if obj.parent is None and obj != root:
            obj.parent = root

    export_collection("SK1", os.path.join(EXPORT_DIR, "SM_SK1.fbx"), root)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(PROJECT, "Blender", "MuseumAssets.blend"))
    print("SK1_DONE")


def make_all():
    make_vostok()
    make_rd0109()
    make_sk1()
    make_guide()
