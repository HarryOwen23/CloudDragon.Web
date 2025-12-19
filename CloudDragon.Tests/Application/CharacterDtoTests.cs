using CloudDragon.Application.DTOs;
using Xunit;

namespace CloudDragon.Tests.Application
{
    public class CharacterDtoTests
    {
        [Fact]
        public void CharacterDto_HasFeaturesCollection()
        {
            var dto = new CharacterDto();
            dto.Features.Add("TestFeature");
            Assert.Contains("TestFeature", dto.Features);
        }
    }
}
