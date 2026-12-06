import bpy
import addon_utils

# Enable MCP for Blender for this session.
addon_utils.enable("blender_mcp", default_set=False, persistent=True)

scene = bpy.context.scene
scene.unit_settings.system = 'METRIC'
scene.unit_settings.scale_length = 1.0

# Start from a clean asset-authoring scene.
for obj in list(bpy.data.objects):
    bpy.data.objects.remove(obj, do_unlink=True)

# Asset collections used by the Blender -> Unity pipeline.
for name in ("00_REFS", "10_HALL", "20_EXHIBITS", "30_GUIDE", "40_PROPS", "90_EXPORT"):
    if name not in bpy.data.collections:
        col = bpy.data.collections.new(name)
        scene.collection.children.link(col)

bpy.ops.wm.save_as_mainfile(filepath=r"C:\Users\Letre\testing_shaba\Blender\MuseumAssets.blend")
print("MUSEUM_BLENDER_READY")
