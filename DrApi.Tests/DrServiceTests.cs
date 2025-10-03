using DrApi.Clients;
using DrApi.Clients.Models;
using DrApi.Services;
using Moq;

namespace DrApi.Tests.Services
{
    public class DrServiceTests
    {
        [Fact]
        public async Task GetChannelsAsync_ReturnsChannelsCorrectly()
        {
            var mockClient = new Mock<IDrApiClient>();
            mockClient.Setup(c => c.GetChannelsAsync(It.IsAny<string>()))
                .ReturnsAsync(new List<DrChannelApiModel>
                {
                    new DrChannelApiModel { Id = 20875, Name = "DR1", CustomFields = new DrChannelCustomFields { IsBrandChannel = "True" } },
                    new DrChannelApiModel { Id = 22463, Name = "TV 2", CustomFields = new DrChannelCustomFields { IsBrandChannel = "False" } }
                });

            var service = new DrService(mockClient.Object);

            var channels = await service.GetChannelsAsync();

            Assert.Equal(2, channels.Count);
            Assert.Contains(channels, c => c.Name == "DR1" && c.IsDrChannel);
            Assert.Contains(channels, c => c.Name == "TV 2" && !c.IsDrChannel);
        }

        [Fact]
        public async Task GetCurrentDrProgramsAsync_ReturnsOnlyCurrentlyAiringPrograms()
        {
            var now = DateTime.UtcNow;
            var mockClient = new Mock<IDrApiClient>();
            mockClient.Setup(c => c.GetChannelsAsync(It.IsAny<string>()))
                .ReturnsAsync(new List<DrChannelApiModel>
                {
                    new DrChannelApiModel { Id = 20875, CustomFields = new DrChannelCustomFields { IsBrandChannel = "True" } },
                    new DrChannelApiModel { Id = 22463, CustomFields = new DrChannelCustomFields { IsBrandChannel = "False" } }
                });

            mockClient.Setup(c => c.GetProgramsAsync(It.IsAny<List<int>>(), It.IsAny<DateTime>(), It.IsAny<ProgramQueryOptions>()))
                .ReturnsAsync(new List<ProgramApiModel>
                {
                    new ProgramApiModel
                    {
                        Id = "1",
                        ChannelId = 20875,
                        StartDate = now.AddMinutes(-5),
                        EndDate = now.AddMinutes(5),
                        Item = new ProgramItem { Title = "Some Title" }
                    },
                    new ProgramApiModel
                    {
                        Id = "2",
                        ChannelId = 20875,
                        StartDate = now.AddHours(-1),
                        EndDate = now.AddMinutes(-30),
                        Item = new ProgramItem { Title = "Some Other Title" }
                    }
                });

            var service = new DrService(mockClient.Object);

            var currentPrograms = await service.GetCurrentDrProgramsAsync();

            Assert.Single(currentPrograms);
            Assert.Equal("Some Title", currentPrograms[0].Title);
            Assert.Equal(20875, currentPrograms[0].ChannelId);
            Assert.True(currentPrograms[0].StartDate <= now && currentPrograms[0].EndDate > now);
        }

        [Fact]
        public async Task GetProgramsByTagAsync_FindsMatchesInKeywords()
        {
            var now = DateTime.UtcNow;
            var channelId = 20875;

            var apiPrograms = new List<ProgramApiModel>
            {
                new ProgramApiModel
                {
                    Id = "1",
                    ChannelId = channelId,
                    StartDate = now.AddMinutes(-10),
                    EndDate = now.AddMinutes(50),
                    Item = new ProgramItem { Title = "Sports Hour", Description = "Football highlights" },
                    Keywords = new List<string> { "Sports", "Football" }
                },
                new ProgramApiModel
                {
                    Id = "2",
                    ChannelId = channelId,
                    StartDate = now.AddHours(1),
                    EndDate = now.AddHours(2),
                    Item = new ProgramItem { Title = "Cooking Show", Description = "Food special" },
                    Keywords = new List<string> { "Food" }
                }
            };

            var mockClient = new Mock<IDrApiClient>();
            mockClient
                .Setup(c => c.GetProgramsAsync(
                    It.Is<List<int>>(ids => ids.Count == 1 && ids[0] == channelId),
                    It.IsAny<DateTime>(),
                    It.IsAny<ProgramQueryOptions>()))
                .ReturnsAsync(apiPrograms);

            var service = new DrService(mockClient.Object);

            var results = await service.GetProgramsByTagAsync(channelId, "football");

            Assert.Single(results);
            Assert.Equal("Sports Hour", results[0].Title);
            Assert.Contains(results[0].Keywords, k => k.Equals("Football", StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public async Task GetProgramsByTagAsync_ReturnsEmptyList_WhenNoMatches()
        {
            var now = DateTime.UtcNow;
            var channelId = 20875;

            var apiPrograms = new List<ProgramApiModel>
            {
                new ProgramApiModel
                {
                    Id = "1",
                    ChannelId = channelId,
                    StartDate = now.AddMinutes(-10),
                    EndDate = now.AddMinutes(50),
                    Item = new ProgramItem { Title = "Sports Hour", Description = "Football highlights" },
                    Keywords = new List<string> { "Sports", "Football" }
                },
                new ProgramApiModel
                {
                    Id = "2",
                    ChannelId = channelId,
                    StartDate = now.AddHours(1),
                    EndDate = now.AddHours(2),
                    Item = new ProgramItem { Title = "Cooking Show", Description = "Food special" },
                    Keywords = new List<string> { "Food" }
                }
            };

            var mockClient = new Mock<IDrApiClient>();
            mockClient
                .Setup(c => c.GetProgramsAsync(
                    It.Is<List<int>>(ids => ids.Count == 1 && ids[0] == channelId),
                    It.IsAny<DateTime>(),
                    It.IsAny<ProgramQueryOptions>()))
                .ReturnsAsync(apiPrograms);

            var service = new DrService(mockClient.Object);

            var results = await service.GetProgramsByTagAsync(channelId, "news");

            Assert.Empty(results);
        }

        [Fact]
        public async Task GetProgramsByTagAsync_FindsMatchesInTitleOrDescription()
        {
            var now = DateTime.UtcNow;
            var channelId = 20875;

            var apiPrograms = new List<ProgramApiModel>
            {
                new ProgramApiModel
                {
                    Id = "1",
                    ChannelId = channelId,
                    StartDate = now.AddMinutes(-10),
                    EndDate = now.AddMinutes(50),
                    Item = new ProgramItem { Title = "Morning News", Description = "Daily football headlines" },
                    Keywords = new List<string> { "News" } // tag not in keywords
                },
                new ProgramApiModel
                {
                    Id = "2",
                    ChannelId = channelId,
                    StartDate = now.AddMinutes(-5),
                    EndDate = now.AddMinutes(55),
                    Item = new ProgramItem { Title = "Cooking Show", Description = "Learn how to cook delicious football-themed recipes today!" },
                    Keywords = new List<string> { "Food" } // tag not in keywords
                }
            };

            var mockClient = new Mock<IDrApiClient>();
            mockClient
                .Setup(c => c.GetProgramsAsync(
                    It.Is<List<int>>(ids => ids.Count == 1 && ids[0] == channelId),
                    It.IsAny<DateTime>(),
                    It.IsAny<ProgramQueryOptions>()))
                .ReturnsAsync(apiPrograms);

            var service = new DrService(mockClient.Object);

            var results = await service.GetProgramsByTagAsync(channelId, "football");

            Assert.Equal(2, results.Count);
            Assert.Contains(results, p => p.Title == "Morning News" || p.Description.Contains("football", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(results, p => p.Title == "Cooking Show" || p.Description.Contains("show", StringComparison.OrdinalIgnoreCase));
        }
    }
}
