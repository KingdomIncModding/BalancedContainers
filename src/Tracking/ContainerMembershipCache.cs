using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using KingdomFoundation.Api;
using UnityEngine;

namespace BalancedContainers
{
    internal sealed class ContainerMembershipCache
    {
        readonly ConditionalWeakTable<WorkspaceObject, ContainerMembershipEntry> entries = new ConditionalWeakTable<WorkspaceObject, ContainerMembershipEntry>();
        int generation;
        readonly Func<WorkspaceObject, IReadOnlyList<WorkspaceObject>> query;
        readonly Func<float> clock;
        internal int Queries { get; private set; }

        internal ContainerMembershipCache(Func<WorkspaceObject, IReadOnlyList<WorkspaceObject>> query = null, Func<float> clock = null)
        {
            this.query = query ?? (container => FoundationApi.WorkspaceAccess.Overlap(container.Position, Vector2Int.RoundToInt(container.Size)));
            this.clock = clock ?? (() => Time.unscaledTime);
        }

        internal void Invalidate() => generation++;

        internal IReadOnlyList<WorkspaceObject> Read(WorkspaceObject container)
        {
            var workspace = FoundationApi.Kingdom?.ActiveWorkspace;
            var entry = entries.GetValue(container, _ => new ContainerMembershipEntry());
            if (entry.Objects != null && entry.Generation == generation && entry.Workspace == workspace
                && entry.Position == container.Position && entry.Size == container.Size
                && entry.BuildingCount == (workspace?.BuildingCount ?? 0) && entry.DecorationCount == (workspace?.DecorationCount ?? 0)
                && clock() < entry.NextRefresh)
                return entry.Objects;

            entry.Objects = query(container);
            entry.Workspace = workspace;
            entry.Position = container.Position;
            entry.Size = container.Size;
            entry.BuildingCount = workspace?.BuildingCount ?? 0;
            entry.DecorationCount = workspace?.DecorationCount ?? 0;
            entry.Generation = generation;
            // Reconcile direct model edits by other mods that do not emit workspace notifications.
            entry.NextRefresh = clock() + 2f;
            Queries++;
            return entry.Objects;
        }
    }
}
