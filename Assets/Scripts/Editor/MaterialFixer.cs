using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace EscapeGame.Editor
{
    public static class MaterialFixer
    {
        public static void FixMaterialsRecursively(GameObject root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            foreach (var renderer in renderers)
            {
                FixRendererMaterials(renderer);
            }
        }

        private static void FixRendererMaterials(Renderer renderer)
        {
            var materials = renderer.sharedMaterials;
            bool modified = false;

            for (int i = 0; i < materials.Length; i++)
            {
                var mat = materials[i];
                if (mat == null) continue;

                // URP/Unlit shader check or just force Standard
                if (mat.shader.name != "Standard" && mat.shader.name != "Legacy Shaders/Diffuse")
                {
                    Material newMat = new Material(Shader.Find("Standard"));
                    newMat.name = mat.name + "_Fixed";
                    
                    // プロパティの移行 (簡易的)
                    if (mat.HasProperty("_BaseColor"))
                        newMat.color = mat.GetColor("_BaseColor");
                    else if (mat.HasProperty("_Color"))
                        newMat.color = mat.GetColor("_Color");
                        
                    if (mat.HasProperty("_MainTex"))
                        newMat.mainTexture = mat.GetTexture("_MainTex");
                    else if (mat.HasProperty("_BaseMap"))
                        newMat.mainTexture = mat.GetTexture("_BaseMap");

                    materials[i] = newMat;
                    modified = true;
                }
            }

            if (modified)
            {
                renderer.sharedMaterials = materials;
            }
        }
    }
}
