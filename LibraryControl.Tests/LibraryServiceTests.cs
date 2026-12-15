using LibraryControl.Core;
using Moq;
using NUnit.Framework;

namespace LibraryControl.Tests;

[TestFixture]
public class LibraryServiceTests
{
    // Примерен тест. НЕ го изтривайте.
    [Test]
    public void CanBorrow_ZeroBooks_ReturnsTrue()
    {
        var rateMock = new Mock<IDailyRateService>();
        var library = new LibraryService(rateMock.Object);

        bool result = library.CanBorrow(0);

        Assert.That(result, Is.True);
    }

    // Добавете тестовете от заданията:
    // 1. [TestCase] при 4, 5 и 6 заети книги.
    [TestCase(4, true)]
    [TestCase(5, false)]
    [TestCase(6, false)]
    public void CanBorrow(int currentLoans, bool expected)
    {
        //arrange
        var rateMock = new Mock<IDailyRateService>();
        var library = new LibraryService(rateMock.Object);
        //act
        var result = library.CanBorrow(currentLoans);
        //assert
        Assert.That(result, Is.EqualTo(expected));
    }
    // 2. Assert.Throws при -1 заети книги.
    [Test]
    public void CanBorrowOutofRangeException()
    {
        //arrange
        var rateMock = new Mock<IDailyRateService>();
        var library = new LibraryService(rateMock.Object);
        //act and assert
        Assert.Throws<ArgumentOutOfRangeException>(() => library.CanBorrow(-1));
    }
    // 3. Setup / Returns: дневна ставка 0.50m за "STUDENT".
    [Test]
    public void GetDailyRate()
    {
        //arrange
        var mock = new Mock<IDailyRateService>();
        mock.Setup(x => x.GetDailyRate("STUDENT")).Returns(0.50m);
        var service = new LibraryService(mock.Object);
        //act
        var result = service.CalculateFine(4, "STUDENT");
        //assert
        // 4. Verify / Times.Oncae за валидно закъснение.
        Assert.That(result, Is.EqualTo(2m));
        mock.Verify(x => x.GetDailyRate("STUDENT"), Times.Once());
    }
    // 5. Verify / Times.Never и It.IsAny<string>() при 0 дни.
    [Test]
    public void CalculateFineZeroDaysReturnZero()
    {
        //Arrange
        var mock = new Mock<IDailyRateService>();
        var service = new LibraryService(mock.Object);
        //act
        var result = service.CalculateFine(0, "STUDENT");
        //Assert
        Assert.That(result, Is.EqualTo(0m));
        mock.Verify(x => x.GetDailyRate(It.IsAny<string>()), Times.Never());
    }
}
