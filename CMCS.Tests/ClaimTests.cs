using System.Security.Claims;
using CMCS.Web.Models;
using NUnit;

namespace CMCS.Tests
{
    public class ClaimTests
    {
        [Xunit.Fact]
        public void TotalAmount_ShouldCalculateCorrectly()
        {
            var claim = new Web.Models.Claim
            {
                HoursWorked = 10,
                HourlyRate = 200
            };

            var expectedTotal = 2000;
            var actualTotal = claim.HoursWorked * claim.HourlyRate;

            Assert.Equals(expectedTotal, actualTotal);
        }
    }
}