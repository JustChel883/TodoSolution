    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo.Core
{
    public record TodoItemDto(Guid Id, string Title, bool IsDone);
}
