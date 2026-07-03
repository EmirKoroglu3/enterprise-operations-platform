using System.Text.Json;
using EOP.Application.Workflows.Models;
using EOP.Domain.Workflows.Entities;
using EOP.Domain.Workflows.Enums;

namespace EOP.Application.Workflows.Designer;

public static class WorkflowDesignerGraphValidator
{
    public static WorkflowDesignerValidationResultDto Validate(IReadOnlyList<WorkflowNode> nodes, IReadOnlyList<WorkflowEdge> edges)
    {
        var issues = new List<WorkflowDesignerValidationIssueDto>();
        var activeNodes = nodes.Where(n => n.IsActive).ToList();
        var activeEdges = edges.ToList();

        if (activeNodes.All(n => n.NodeType != WorkflowNodeType.Start))
            issues.Add(new("MissingStart", "Workflow must have a Start node.", "Error"));

        if (activeNodes.All(n => n.NodeType != WorkflowNodeType.End))
            issues.Add(new("MissingEnd", "Workflow must have an End node.", "Error"));

        var startIds = activeNodes.Where(n => n.NodeType == WorkflowNodeType.Start).Select(n => n.Id).ToHashSet();
        var endIds = activeNodes.Where(n => n.NodeType == WorkflowNodeType.End).Select(n => n.Id).ToHashSet();
        var nodeIds = activeNodes.Select(n => n.Id).ToHashSet();
        var adjacency = activeEdges.GroupBy(e => e.FromNodeId).ToDictionary(g => g.Key, g => g.Select(e => e.ToNodeId).ToList());

        foreach (var edge in activeEdges)
        {
            if (!nodeIds.Contains(edge.FromNodeId) || !nodeIds.Contains(edge.ToNodeId))
                issues.Add(new("InvalidEdge", "Edge references a missing node.", "Error", EdgeId: edge.Id));
        }

        foreach (var node in activeNodes.Where(n => n.NodeType != WorkflowNodeType.End))
        {
            if (!activeEdges.Any(e => e.FromNodeId == node.Id))
                issues.Add(new("DeadEnd", $"Node '{node.Name}' has no outgoing connections.", "Warning", node.Id));
        }

        foreach (var node in activeNodes.Where(n => !startIds.Contains(n.Id)))
        {
            if (!activeEdges.Any(e => e.ToNodeId == node.Id))
                issues.Add(new("OrphanNode", $"Node '{node.Name}' is not reachable (no incoming edge).", "Warning", node.Id));
        }

        if (startIds.Count > 0 && HasCycle(startIds.First(), adjacency, nodeIds))
            issues.Add(new("LoopDetected", "Workflow graph contains a cycle.", "Error"));

        if (startIds.Count > 0 && endIds.Count > 0 && !CanReachAny(startIds.First(), endIds, adjacency))
            issues.Add(new("NoPathToEnd", "No execution path from Start to End.", "Error"));

        return new WorkflowDesignerValidationResultDto(issues.All(i => i.Severity != "Error"), issues);
    }

    public static List<WorkflowSimulationStepDto> BuildSimulationTimeline(
        IReadOnlyList<WorkflowNode> nodes,
        IReadOnlyList<WorkflowEdge> edges,
        DateTimeOffset startAt)
    {
        var steps = new List<WorkflowSimulationStepDto>();
        var start = nodes.FirstOrDefault(n => n.NodeType == WorkflowNodeType.Start && n.IsActive);
        if (start is null) return steps;

        var current = start.Id;
        var visited = new HashSet<Guid>();
        var index = 0;
        var at = startAt;

        while (visited.Add(current) && nodes.FirstOrDefault(n => n.Id == current) is { } node)
        {
            steps.Add(new WorkflowSimulationStepDto(index++, node.Id, node.NodeType, node.Name, $"Simulated {node.NodeType}", at));
            at = at.AddSeconds(1);
            if (node.NodeType == WorkflowNodeType.End) break;
            var nextEdge = edges.FirstOrDefault(e => e.FromNodeId == current);
            if (nextEdge is null) break;
            current = nextEdge.ToNodeId;
        }

        return steps;
    }

    public static string SerializeGraph(
        Guid workflowVersionId,
        IReadOnlyList<WorkflowDesignerNodeDto> nodes,
        IReadOnlyList<WorkflowDesignerEdgeDto> edges,
        WorkflowDesignerViewportDto? viewport) =>
        JsonSerializer.Serialize(new { workflowVersionId, nodes, edges, viewport, schemaVersion = "designer-v1" });

    private static bool HasCycle(Guid start, Dictionary<Guid, List<Guid>> adjacency, HashSet<Guid> nodeIds)
    {
        var visiting = new HashSet<Guid>();
        var visited = new HashSet<Guid>();

        bool Dfs(Guid id)
        {
            if (!nodeIds.Contains(id)) return false;
            if (visiting.Contains(id)) return true;
            if (visited.Contains(id)) return false;
            visiting.Add(id);
            if (adjacency.TryGetValue(id, out var next))
            {
                foreach (var n in next)
                {
                    if (Dfs(n)) return true;
                }
            }
            visiting.Remove(id);
            visited.Add(id);
            return false;
        }

        return Dfs(start);
    }

    private static bool CanReachAny(Guid start, HashSet<Guid> targets, Dictionary<Guid, List<Guid>> adjacency)
    {
        var queue = new Queue<Guid>();
        var seen = new HashSet<Guid> { start };
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var id = queue.Dequeue();
            if (targets.Contains(id)) return true;
            if (!adjacency.TryGetValue(id, out var next)) continue;
            foreach (var n in next.Where(seen.Add))
                queue.Enqueue(n);
        }
        return false;
    }
}
