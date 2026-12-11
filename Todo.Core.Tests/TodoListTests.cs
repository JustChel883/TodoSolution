using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo.Core.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void Add_IncreasesCount()
        {
            var list = new TodoList();
            list.Add(" task ");
            Assert.Equal(1, list.Count);
            Assert.Equal("task", list.Items.First().Title);
        }
        [Fact]
        public void Remove_ById_Works()
        {
            var list = new TodoList();
            var item = list.Add("a");
            Assert.True(list.Remove(item.Id));
            Assert.Equal(0, list.Count);
        }
        [Fact]
        public void Find_ReturnsMatches()
        {
            var list = new TodoList();
            list.Add("Buy milk");
            list.Add("Read book");
            var found = list.Find("buy").ToList();
            Assert.Single(found);
            Assert.Equal("Buy milk", found[0].Title);
        }

        [Fact]
        public void Save_And_Load_RoundTrip()
        {
            var path = Path.GetTempFileName();
            try
            {
                var list = new TodoList();
                list.Add("one");
                list.Add("two").MarkDone();
                list.Save(path);

                var loaded = new TodoList();
                loaded.Load(path);

                Assert.Equal(2, loaded.Count);
                Assert.Equal(list.Items[0].Id, loaded.Items[0].Id);
                Assert.Equal("two", loaded.Items[1].Title);
                Assert.True(loaded.Items[1].IsDone);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void Load_ReplacesExistingItems()
        {
            var path = Path.GetTempFileName();
            try
            {
                var source = new TodoList();
                source.Add("saved");
                source.Save(path);

                var target = new TodoList();
                target.Add("old");
                target.Load(path);

                Assert.Equal(1, target.Count);
                Assert.Equal("saved", target.Items[0].Title);
            }
            finally
            {
                File.Delete(path);
            }


        }
    }
}
