using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class TreeBuilderTests
{
    [TestMethod]
    public void Build_Example_ReturnsCorrectTree()
    {
        string[] lines = { "A", "BEGIN B", "BEGIN C", "END", "BEGIN D", "END", "END", "BEGIN E", "END" };
        string expected = string.Join(Environment.NewLine, "A", "├─B", "│ ├─C", "│ └─D", "└─E");

        Assert.AreEqual(expected, TreeBuilder.Build(lines));
    }

    [TestMethod]
    public void Build_EmptyLines_DoesNotSkipDirectories()
    {
        string[] lines = { "A", "", "BEGIN B", " ", "END", "", "BEGIN C", "END", "" };
        string expected = string.Join(Environment.NewLine, "A", "├─B", "└─C");

        Assert.AreEqual(expected, TreeBuilder.Build(lines));
    }

    [TestMethod]
    public void Build_NestedLastBranch_ReturnsCorrectIndent()
    {
        string[] lines = { "A", "BEGIN B", "BEGIN C", "END", "END", "BEGIN D", "BEGIN E", "END", "END" };
        string expected = string.Join(Environment.NewLine, "A", "├─B", "│ └─C", "└─D", "  └─E");

        Assert.AreEqual(expected, TreeBuilder.Build(lines));
    }

    [TestMethod]
    public void Build_RootOnly_ReturnsRoot()
    {
        Assert.AreEqual("A", TreeBuilder.Build(new[] { "A" }));
    }

    [TestMethod]
    public void Build_DirectoryName_ReturnsNameWithoutExtraSpace()
    {
        string[] lines = { "A", "  BEGIN My folder  ", "END" };
        string expected = string.Join(Environment.NewLine, "A", "└─My folder");

        Assert.AreEqual(expected, TreeBuilder.Build(lines));
    }

    [TestMethod]
    public void Build_Twice_DoesNotRetainPreviousState()
    {
        TreeBuilder.Build(new[] { "A", "BEGIN B", "END" });

        Assert.AreEqual("C", TreeBuilder.Build(new[] { "C" }));
    }

    [TestMethod]
    public void Build_EmptyFile_ThrowsFormatException()
    {
        Assert.ThrowsException<FormatException>(() => TreeBuilder.Build(Array.Empty<string>()));
    }

    [TestMethod]
    public void Build_MissingEnd_ThrowsFormatException()
    {
        Assert.ThrowsException<FormatException>(() => TreeBuilder.Build(new[] { "A", "BEGIN B" }));
    }

    [TestMethod]
    public void Build_ExtraEnd_ThrowsFormatException()
    {
        Assert.ThrowsException<FormatException>(() => TreeBuilder.Build(new[] { "A", "END" }));
    }

    [TestMethod]
    public void Build_InvalidLine_ThrowsFormatException()
    {
        Assert.ThrowsException<FormatException>(() => TreeBuilder.Build(new[] { "A", "B" }));
    }
}
