using EA.PMWeb.Core;
using EA.PMWeb.Core.ViewModels;
using Microsoft.Extensions.Logging;
using Moq;
using System.Linq;
using System;
using wdjrnltopmw.Models;
using wdjrnltopmw.Options;
using Xunit;

namespace wdjrnltopmw.UnitTests
{
    public class PMWebManagerTests
    {
        public PMWebManager _pmwebManager;
        public PMWebManagerTests()
        {
            DRATaskOptions options = new DRATaskOptions();
            //public PMWebManager(IPMWebProvider pmwebProvider, ILogger<PMWebManager> logger, DRATaskOptions draTaskOptions)
            var pmwebProvider = new Mock<IPMWebProvider>();
            var logger = new Mock<ILogger<PMWebManager>>();
            _pmwebManager = new PMWebManager(pmwebProvider.Object, logger.Object, options);

        }
        [Theory]
        [InlineData("3333333.33")]
        [InlineData("213176612.45")]
        [InlineData("5286040.97")]
        [InlineData("7628445.71")]
        [InlineData("278199.58")]  //Actual failure
        public void PMWebManager_PmwebdataMap_Parses_The_Correct_Number(string NumberToTest)
        {
            //Arrange
            var input = new InputToPMWebJournal { Amount = NumberToTest };
            input.AccountingDate = DateTimeOffset.UtcNow.ToString();

            var output = new JournalEntryViewModel();
            //Act
            _pmwebManager.PmwebdataMap(input, output);

            //Assert
            Assert.True(decimal.Parse(NumberToTest) == output.JournalEntryDetailInfo.First().TotalAmount);
            Assert.True(Convert.ToDecimal(float.Parse(NumberToTest)) != output.JournalEntryDetailInfo.First().TotalAmount);
            //var result = float.Parse(NumberToTest);
        }
    }
}
