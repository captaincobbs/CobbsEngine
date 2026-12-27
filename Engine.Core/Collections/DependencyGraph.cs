namespace Engine.Core.Collections
{
    /// <summary>Represents a directed graph of items and their dependencies.</summary>
    /// <remarks>Each item can have zero or more dependencies, and each dependency can have zero or more dependents.
    /// The graph maintains both dependency and dependent relationships to allow efficient lookups in either direction.</remarks>
    /// <typeparam name="T">The type of items stored in the graph.</typeparam>
    public class DependencyGraph<T> where T : notnull
    {
        private readonly Dictionary<T, HashSet<T>> dependencies;
        private readonly Dictionary<T, HashSet<T>> dependents;

        /// <summary>Gets the number of items contained in the graph.</summary>
        public int Count => dependencies.Count;
        /// <summary>Gets all items contained in the graph.</summary>
        public IEnumerable<T> Nodes => dependencies.Keys;

        public DependencyGraph()
        {
            dependencies = [];
            dependents = [];
        }

        /// <summary>Adds an item to the graph without any dependencies.</summary>
        /// <param name="item">The item to add.</param>
        /// <remarks>If the item already exists in the graph, no changes are made.</remarks>
        public void Add(T item)
        {
            dependencies.TryAdd(item, []);
            dependents.TryAdd(item, []);
        }

        /// <summary>Adds multiple items and their associated dependencies to the graph.</summary>
        /// <param name="items">A dictionary where each key is an item and its value contains the items that it depends on.</param>
        /// <remarks>Items that are already present in the graph will have their dependencies combined with the associated set.</remarks>
        public void Add(Dictionary<T, HashSet<T>> items)
        {
            foreach (KeyValuePair<T, HashSet<T>> item in items)
            {
                Add(item.Key, item.Value);
            }
        }

        /// <summary>Adds a dependency relationship between two items.</summary>
        /// <param name="item">The item that depends on <paramref name="dependency"/>.</param>
        /// <param name="dependency">The item that <paramref name="item"/> depends on.</param>
        /// <returns><see langword="true"/> if the dependency was added, otherwise <see langword="false"/>.</returns>
        /// <remarks>Both items are automatically added to the graph if they do not already exist.</remarks>
        public bool Add(T item, T dependency)
        {
            Add(item);
            Add(dependency);

            if (!dependencies[item].Add(dependency))
            {
                return false;
            }

            dependents[dependency].Add(item);
            return true;
        }

        /// <summary>Adds an item and its dependencies to the graph.</summary>
        /// <param name="item">The item to add or update.</param>
        /// <param name="dependencies">The collection of items that <paramref name="item"/> depends on.</param>
        /// <remarks>If <paramref name="item"/> already exists, its existing dependencies are combined with <paramref name="dependencies"/>.
        /// Dependencies that are not already present in the graph are automatically added.</remarks>
        public void Add(T item, HashSet<T> dependencies)
        {
            Add(item);
            foreach (T dependency in dependencies)
            {
                Add(item, dependency);
            }
        }

        /// <summary>Removes an item and all associated dependency relationships from the graph.</summary>
        /// <param name="item">The item to remove.</param>
        /// <returns><see langword="true"/> if the item was removed, otherwise <see langword="false"/>.</returns>
        /// <remarks>Removing an item also removes it from the dependency collections of its dependents and from the dependent collections of its dependencies.</remarks>
        public bool Remove(T item)
        {
            if (!dependencies.TryGetValue(item, out HashSet<T>? value))
            {
                return false;
            }

            foreach (T dependency in value)
            {
                dependents[dependency].Remove(item);
            }

            foreach (T dependent in dependents[item])
            {
                dependencies[dependent].Remove(item);
            }

            dependencies.Remove(item);
            dependents.Remove(item);

            return true;
        }

        /// <summary>Removes a dependency relationship between two items.</summary>
        /// <param name="item">The item to remove the dependency from.</param>
        /// <param name="dependency">The dependency to remove.</param>
        /// <returns><see langword="true"/> if the depedency was removed, otherwise <see langword="false"/>.</returns>
        public bool RemoveDependency(T item, T dependency)
        {
            if (!dependencies.TryGetValue(item, out HashSet<T>? itemDependencies))
            {
                return false;
            }

            if (!itemDependencies.Remove(dependency))
            {
                return false;
            }

            dependents[dependency].Remove(item);
            return true;
        }

        /// <summary>Removes the specified dependencies from the item.</summary>
        /// <param name="item">The item whose dependencies are removed.</param>
        /// <param name="dependencies">The dependencies to remove from the item.</param>
        /// <remarks>Dependencies that do not exist or are not associated with <paramref name="item"/> are ignored.</remarks>
        public void RemoveDependencies(T item, HashSet<T> dependencies)
        {
            foreach (T dependency in dependencies)
            {
                RemoveDependency(item, dependency);
            }
        }

        /// <summary>Determines whether an item directly depends on another item.</summary>
        /// <param name="item">The item whose dependencies will be checked.</param>
        /// <param name="dependency">The potential dependency to look for.</param>
        /// <returns><see langword="true"/> if <paramref name="item"/> directly depends on <paramref name="dependency"/>, otherwise <see langword="false"/>.</returns>
        public bool HasDependency(T item, T dependency) => dependencies.TryGetValue(item, out HashSet<T>? itemDependencies) && itemDependencies.Contains(dependency);

        /// <summary>Gets all direct dependencies of an item.</summary>
        /// <param name="item">The item whose dependencies will be retrieved.</param>
        /// <returns>A collection of items that <paramref name="item"/> depends on.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when <paramref name="item"/> does not exist within the graph</exception>
        public IEnumerable<T> GetDependencies(T item)
        {
            if (!dependencies.TryGetValue(item, out HashSet<T>? itemDependencies))
            {
                throw new KeyNotFoundException($"The item '{item}' does not exist in the DependencyGraph");
            }

            return itemDependencies;
        }

        /// <summary>Gets all direct dependents of an item.</summary>
        /// <param name="item">The item whose dependents will be retrieved.</param>
        /// <returns>A collection of items that directly depend on <paramref name="item"/>.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when <paramref name="item"/> does not exist in the graph.</exception>
        public IEnumerable<T> GetDependents(T item)
        {
            if (!dependents.TryGetValue(item, out HashSet<T>? itemDependents))
            {
                throw new KeyNotFoundException($"The item '{item}' does not exist in the DependencyGraph");
            }

            return itemDependents;
        }

        /// <summary>Creates an ordered collection of tiers representing the dependency order of all items in the graph.</summary>
        /// <param name="comparison">An optional comparison used to sort items within each tier.</param>
        /// <returns>A collection of tiers containing all items in the graph.
        /// Items within a tier have no unresolved dependencies on items in that same tier,
        /// and all dependencies are contained in preceding tiers.</returns>
        /// <remarks>Items with no dependencies are placed in the first tier. Subsequent tiers contain items whose dependencies have all been assigned to preceding tiers.<br/>
        /// The comparison is applied only to items within individual tiers, it does not affect the dependency ordering between tiers.<br/>
        /// The resulting tiers can be processed sequentially, while items within the same tier can be processed independently.</remarks>
        /// <exception cref="InvalidOperationException">Thrown when a circular dependency is detected in the graph.</exception>
        public List<List<T>> CreateTiers(Comparison<T>? comparison = null)
        {
            Dictionary<T, int> dependencyCounts = [];
            foreach (T node in Nodes)
            {
                dependencyCounts[node] = dependencies[node].Count;
            }

            Queue<T> available = [];
            foreach (KeyValuePair<T, int> node in dependencyCounts)
            {
                if (node.Value == 0)
                {
                    available.Enqueue(node.Key);
                }
            }

            List<List<T>> tiers = [];
            int processed = 0;

            while (available.Count > 0)
            {
                int tierCount = available.Count;
                List<T> tier = new(tierCount);

                for (int index = 0; index < tierCount; index++)
                {
                    T node = available.Dequeue();
                    tier.Add(node);
                    processed++;

                    foreach (T dependent in dependents[node])
                    {
                        dependencyCounts[dependent]--;
                        if (dependencyCounts[dependent] == 0)
                        {
                            available.Enqueue(dependent);
                        }
                    }
                }

                if (comparison is not null)
                {
                    tier.Sort(comparison);
                }

                tiers.Add(tier);
            }

            if (processed != Count)
            {
                List<T>? cycle = FindCircularDependency();
                if (cycle is not null)
                {
                    throw new InvalidOperationException($"Circular dependency detected: {string.Join(" ->", cycle)}");
                }

                throw new InvalidOperationException($"Circular dependency detected, but unabled to determine where");
            }

            return tiers;
        }

        private List<T>? FindCircularDependency()
        {
            HashSet<T> visited = [];
            HashSet<T> visiting = [];
            List<T> path = [];
            Dictionary<T, int> pathIndices = [];
            foreach (T item in Nodes)
            {
                if (FindCircularDependency(item, visited, visiting, path, pathIndices, out List<T>? cycle))
                {
                    return cycle;
                }
            }

            return null;
        }

        private bool FindCircularDependency(T item, HashSet<T> visited, HashSet<T> visiting, List<T> path, Dictionary<T, int> pathIndices, out List<T>? cycle)
        {
            cycle = null;
            if (visiting.Contains(item))
            {
                int cycleStart = pathIndices[item];
                cycle = path.GetRange(cycleStart, path.Count - cycleStart);
                cycle.Add(item);
                return true;
            }

            if (visited.Contains(item))
            {
                return false;
            }

            visiting.Add(item);
            pathIndices[item] = path.Count;
            path.Add(item);

            foreach (T dependency in dependencies[item])
            {
                if (FindCircularDependency(dependency, visited, visiting, path, pathIndices, out cycle))
                {
                    return true;
                }
            }

            path.RemoveAt(path.Count - 1);
            pathIndices.Remove(item);
            visiting.Remove(item);
            visited.Add(item);

            return false;
        }

        /// <summary>Removes all items and dependency relationships from the graph.</summary>
        /// <remarks>After this operation, the graph will contain no items.</remarks>
        public void Clear()
        {
            dependencies.Clear();
            dependents.Clear();
        }
    }
}
