using PersonalRegisterLexNet2026.Helpers;
using PersonalRegisterLexNet2026.UI;

namespace PersonalRegisterLexNet2026Tests
{
    public class UtilTests
    {
        [Fact]
        public void AskForString_ShouldReturnExpectedString()
        {
            //Arrange
            const string expected = "Some value";
            var mockUI = new MockUI();
            mockUI.SetInput = expected;
            //Act
            var actual = Util.AskForString("", mockUI);
            //Assert
            Assert.Equal(expected, actual);
        }
    }
}
