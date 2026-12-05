using NUnit.Framework;
using UnityEngine.UIElements;
using XXXL0C.Inspector.Editor;

namespace XXXL0C.Inspector.Tests.EditMode
{
    public sealed class GroupTreeTest
    {
        [Test]
        public void TabGroupのパスからページを解決する()
        {
            VisualElement rootContent = new VisualElement();
            GroupTree tree = new GroupTree();
            GroupNode root = tree.CreateRoot("root", rootContent);
            TabGroupFactory factory = new TabGroupFactory();

            GroupNode basicPage = tree.Resolve(root, "詳細/基本", factory);
            GroupNode extraPage = tree.Resolve(root, "詳細/補足", factory);

            Assert.That(basicPage.IsPage, Is.True);
            Assert.That(extraPage.IsPage, Is.True);
            Assert.That(basicPage.FactoryType, Is.EqualTo(typeof(TabGroupFactory)));
            Assert.That(extraPage.Key, Is.EqualTo("root/詳細/補足"));
            Assert.That(rootContent.childCount, Is.EqualTo(1));
        }
    }
}
