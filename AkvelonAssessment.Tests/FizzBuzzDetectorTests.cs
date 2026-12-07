namespace AkvelonAssessment.Tests
{
    public class FizzBuzzDetectorTests
    {
        private readonly FizzBuzzDetector _detector = new();

        [Fact]
        public void GetOverlappings_OfficialExample_ReturnsExpectedOutputAndCount()
        {
            // Arrange
            string input = "Mary had a little lamb\n" +
                           "Little lamb, little lamb\n" +
                           "Mary had a little lamb\n" +
                           "It's fleece was white as snow";

            string expectedOutput = "Mary had Fizz little Buzz\n" +
                                    "Fizz lamb, little Fizz\n" +
                                    "Buzz had Fizz little lamb\n" +
                                    "FizzBuzz fleece was Fizz as Buzz";

            // Act
            Result result = _detector.GetOverlappings(input);

            // Assert
            Assert.Equal(expectedOutput, result.OutputString);
            Assert.Equal(9, result.Count);
        }

        [Fact]
        public void GetOverlappings_WithSymbolsAndNumbers_ProcessesOnlyWords()
        {
            // Arrange
            string input = "Word1,   word2... 12345!! word4 - word5?";
            string expectedOutput = "Word1,   word2... Fizz!! word4 - Buzz?";

            // Act
            Result result = _detector.GetOverlappings(input);

            // Assert
            Assert.Equal(expectedOutput, result.OutputString);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void GetOverlappings_OnlySymbolsAndWhitespaces_ReturnsSameStringWithZeroCount()
        {
            // Arrange
            string input = "!@# $%^ &*() ---   ";

            // Act
            Result result = _detector.GetOverlappings(input);

            // Assert
            Assert.Equal(input, result.OutputString);
            Assert.Equal(0, result.Count);
        }

        [Fact]
        public void GetOverlappings_NullInput_ThrowsArgumentNullException()
        {
            // Arrange
            string input = null!;

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => _detector.GetOverlappings(input));
        }

        [Theory]
        [InlineData("short")] 
        [InlineData("123456")] 
        public void GetOverlappings_InvalidLength_ThrowsArgumentException(string invalidInput)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => _detector.GetOverlappings(invalidInput));
        }
    }
}
