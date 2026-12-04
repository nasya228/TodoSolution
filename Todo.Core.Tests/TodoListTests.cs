using Xunit;
using Todo.Core;
using System.Linq;

namespace Todo.Core.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void Add_IncreasesCount()
        {
            var list = new TodoList();
            list.Add("  task  ");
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
        public void Remove_UnknownId_ReturnsFalse()
        {
            var list = new TodoList();
            list.Add("a");
            Assert.False(list.Remove(Guid.NewGuid()));
            Assert.Equal(1, list.Count);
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
        public void Find_NullSubstring_ReturnsAll()
        {
            var list = new TodoList();
            list.Add("a");
            list.Add("b");
            Assert.Equal(2, list.Find(null!).Count());
        }

        [Fact]
        public void Add_NullTitle_Throws()
        {
            var list = new TodoList();
            Assert.Throws<ArgumentNullException>(() => list.Add(null!));
        }

        [Fact]
        public void SaveAndLoad_RestoresItems()
        {
            var path = Path.Combine(Path.GetTempPath(), $"todo_{Guid.NewGuid()}.json");
            try
            {
                var list = new TodoList();
                var first = list.Add("Buy milk");
                list.Add("Read book");
                first.MarkDone();

                list.Save(path);

                var loaded = new TodoList();
                loaded.Load(path);

                Assert.Equal(2, loaded.Count);
                Assert.Equal(first.Id, loaded.Items[0].Id);
                Assert.Equal("Buy milk", loaded.Items[0].Title);
                Assert.True(loaded.Items[0].IsDone);
                Assert.Equal("Read book", loaded.Items[1].Title);
                Assert.False(loaded.Items[1].IsDone);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Fact]
        public void Load_ReplacesExistingItems()
        {
            var path = Path.Combine(Path.GetTempPath(), $"todo_{Guid.NewGuid()}.json");
            try
            {
                var source = new TodoList();
                source.Add("saved");
                source.Save(path);

                var target = new TodoList();
                target.Add("old 1");
                target.Add("old 2");
                target.Load(path);

                Assert.Single(target.Items);
                Assert.Equal("saved", target.Items[0].Title);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Fact]
        public void Save_EmptyList_LoadsEmptyList()
        {
            var path = Path.Combine(Path.GetTempPath(), $"todo_{Guid.NewGuid()}.json");
            try
            {
                new TodoList().Save(path);
                var loaded = new TodoList();
                loaded.Add("x");
                loaded.Load(path);
                Assert.Equal(0, loaded.Count);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Fact]
        public void Load_MissingFile_Throws()
        {
            var list = new TodoList();
            Assert.Throws<FileNotFoundException>(() => list.Load(Path.Combine(Path.GetTempPath(), "no_such_file.json")));
        }

        [Fact]
        public void SaveLoad_InvalidPath_Throws()
        {
            var list = new TodoList();
            Assert.Throws<ArgumentException>(() => list.Save(" "));
            Assert.Throws<ArgumentException>(() => list.Load(""));
        }
    }
}
