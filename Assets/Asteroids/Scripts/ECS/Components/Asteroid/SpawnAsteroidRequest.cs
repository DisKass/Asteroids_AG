using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.ECS
{
    public struct SpawnAsteroidRequest : IComponent
    {
        public Vector2 position;
        public AsteroidSize size;
    }
}
