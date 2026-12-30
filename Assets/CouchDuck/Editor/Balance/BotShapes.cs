using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Content;
using CouchDuck.Game.Boot;
using CouchDuck.Game.Ducks;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CouchDuck.Editor.Balance
{
    /// <summary>What a bullet can hit on one kind of duck, for a duck at full size.</summary>
    public sealed class BotShape
    {
        /// <summary>The body: a line as thick as this.</summary>
        public Vector3 Tail, Nose;
        public float Radius;
        public Vector3 Head;
        public float HeadRadius;
        /// <summary>Only on an airship.</summary>
        public Vector3[] Targets;
        public float TargetRadius;
        /// <summary>Where the ducks inside it come out.</summary>
        public Vector3 Hatch;
        public bool Thick;
    }

    /// <summary>Takes the content and the hit shapes out of the game scene, so the bot plays with what the game really has.</summary>
    public static class BotShapes
    {
        public static (GameContent content, Dictionary<string, BotShape> shapes) FromScene()
        {
            var scene = EditorSceneManager.OpenPreviewScene(SceneBuilder.ScenePath);
            try
            {
                T Find<T>() where T : Component => scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<T>(true)).First();
                return (Find<HuntRunner>().ReadContent(), Find<DuckFlock>().Templates.ToDictionary(duck => duck.Type, Of));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        static BotShape Of(DuckView duck)
        {
            var target = duck.GetComponent<DuckTarget>();
            var shape = new BotShape { Hatch = duck.transform.InverseTransformPoint(duck.Hatch), Thick = duck.Thick };
            (shape.Head, shape.HeadRadius) = target.HeadShape;
            (shape.Targets, shape.TargetRadius) = target.Targets;
            // The boss that is a swarm has none that matters, bullets hit its birds.
            if (!duck.TryGetComponent<CapsuleCollider>(out var body)) return shape;
            var half = Vector3.forward * Math.Max(0f, body.height / 2f - body.radius);
            (shape.Tail, shape.Nose, shape.Radius) = (body.center - half, body.center + half, body.radius);
            return shape;
        }
    }
}
