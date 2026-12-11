    using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Todo.Core.Todo.Core;
namespace Todo.Core
{
    public class TodoList
    {
        private readonly List<TodoItem> _items = new();

        public IReadOnlyList<TodoItem> Items => _items.AsReadOnly();

        public TodoItem Add(string title)
        {
            var item = new TodoItem(title);
            _items.Add(item);
            return item;
        }

        public bool Remove(Guid id) => _items.RemoveAll(i => i.Id == id) > 0;

        public IEnumerable<TodoItem> Find(string substring) =>
            _items.Where(i => i.Title.Contains(substring ?? string.Empty,
                                               StringComparison.OrdinalIgnoreCase));

        public int Count => _items.Count;

        public void Save(string path)
        {
            var dto = _items.Select(i => new TodoItemDto(i.Id, i.Title, i.IsDone)).ToList();
            File.WriteAllText(path, JsonSerializer.Serialize(dto));
        }

        public void Load(string path)
        {
            var dto = JsonSerializer.Deserialize<List<TodoItemDto>>(File.ReadAllText(path)) ?? new();
            _items.Clear();
            _items.AddRange(dto.Select(d => new TodoItem(d.Id, d.Title, d.IsDone)));
        }
    }
}