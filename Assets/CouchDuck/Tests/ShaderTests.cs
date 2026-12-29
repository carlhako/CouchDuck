using System.Collections.Generic;
using System.Linq;
using CouchDuck.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

namespace CouchDuck.Tests
{
    /// <summary>A shader that does not work makes no error in the game. You just see something bright purple.</summary>
    public class ShaderTests
    {
        static IEnumerable<string> Files => ShaderCare.Files;

        [TestCaseSource(nameof(Files))]
        public void Every_shader_works_on_the_screen_and_in_the_headset(string file)
        {
            Assert.That(ShaderCare.Works(file), "Unity cannot use it. If the file is right, import it again");
            var pass = ShaderUtil.GetShaderData(AssetDatabase.LoadAssetAtPath<Shader>(file)).GetSerializedSubshader(0).GetPass(0);
            // The second one draws both eyes at once.
            foreach (var keywords in new[] { new string[0], new[] { "STEREO_INSTANCING_ON" } })
            foreach (var type in new[] { ShaderType.Vertex, ShaderType.Fragment })
            {
                var made = pass.CompileVariant(type, keywords, ShaderCompilerPlatform.D3D, BuildTarget.StandaloneWindows64);
                Assert.That(made.Success, $"{type} {string.Join(" ", keywords)}: {string.Join(", ", made.Messages.Select(m => m.message))}");
            }
        }
    }
}
