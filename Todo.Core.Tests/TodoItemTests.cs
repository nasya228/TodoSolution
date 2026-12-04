using Xunit;
using Todo.Core;

namespace Todo.Core.Tests
{
    public class TodoItemTests
    {
        [Fact]
        public void Constructor_TrimsTitle_AndIsNotDone()
        {
            var item = new TodoItem("  hello ");
            Assert.Equal("hello", item.Title);
            Assert.False(item.IsDone);
            Assert.NotEqual(Guid.Empty, item.Id);
        }

        [Fact]
        public void MarkDone_And_MarkUndone_ChangeState()
        {
            var item = new TodoItem("a");
            item.MarkDone();
            Assert.True(item.IsDone);
            item.MarkUndone();
            Assert.False(item.IsDone);
        }

        [Fact]
        public void Rename_ChangesTitle()
        {
            var item = new TodoItem("a");
            item.Rename("  new title ");
            Assert.Equal("new title", item.Title);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Rename_EmptyTitle_Throws(string title)
        {
            var item = new TodoItem("a");
            Assert.Throws<ArgumentException>(() => item.Rename(title));
        }
    }
}
