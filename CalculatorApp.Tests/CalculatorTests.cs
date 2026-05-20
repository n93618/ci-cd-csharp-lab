using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xunit;
using CalculatorApp;

namespace CalculatorApp.Tests
{
    public class CalculatorTests
    {
        [Fact]
        public void Add_ShouldReturnSum_WhenTwoNumbersArePositive()
        {
            // Arrange (подготовка)
            Calculator calc = new Calculator();

            // Act (действие)
            int result = calc.Add(3, 5);

            // Assert (проверка)
            Assert.Equal(8, result);
        }
    }
}
