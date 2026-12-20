using System.Collections.Generic;
using KingdomFoundation.Api;
using UnityEngine;

namespace BalancedContainers
{
    internal sealed class ContainerMembershipEntry
    {
        internal GameWorkspace Workspace;
        internal Vector2Int Position;
        internal Vector2 Size;
        internal int BuildingCount, DecorationCount, Generation;
        internal float NextRefresh;
        internal IReadOnlyList<WorkspaceObject> Objects;
    }
}
