// using AutoFixture.Xunit2;
// using FluentAssertions;
// using Moq;
// using Movies.Domain.Exceptions;
// using Movies.Domain.Models;
// using Movies.Domain.Ports;
// using MoviesApi.Services;
//
// namespace Movies.Api.Tests.Unit.Services;
//
// public class MovieSearchServiceTests
// {
//     [Theory, AutoData]
//     public async Task SearchByToken_ReturnsDto_WhenProviderReturnsMovie(MovieSearchResponse domainMovie)
//     {
//         // Arrange
//         var mockProvider = new Mock<IMovieSearchPort>();
//         mockProvider
//             .Setup(p => p.SearchByToken(It.IsAny<string>(), It.IsAny<CancellationToken>()))
//             .ReturnsAsync(domainMovie);
//
//         var service = new MovieSearchService(new[] { mockProvider.Object });
//
//         // Act
//         var result = await service.SearchByToken(domainMovie.Title);
//
//         // Assert
//         result.Should().BeEquivalentTo(domainMovie);
//     }
//
//     [Theory, AutoData]
//     public async Task SearchByToken_ThrowsMovieNotFoundException_WhenProviderThrowsNotFound(string searchToken)
//     {
//         // Arrange
//         var mockProvider = new Mock<IMovieSearchPort>();
//         mockProvider
//             .Setup(p => p.SearchByToken(It.IsAny<string>(), It.IsAny<CancellationToken>()))
//             .ThrowsAsync(new MovieNotFoundException("Movie not found"));
//
//         var service = new MovieSearchService(new[] { mockProvider.Object });
//
//         // Act & Assert
//         var ex = await Assert.ThrowsAsync<MovieNotFoundException>(() => service.SearchByToken(searchToken));
//         ex.Message.Should().Contain("Movie not found");
//     }
//
//     [Theory, AutoData]
//     public async Task SearchByToken_ReturnsFirstSuccessfulResult_WhenMultipleProviders(MovieSearchResponse successfulMovie)
//     {
//         // Arrange
//         var mockProvider1 = new Mock<IMovieSearchPort>();
//         var mockProvider2 = new Mock<IMovieSearchPort>();
//
//         mockProvider1
//             .Setup(p => p.SearchByToken(It.IsAny<string>(), It.IsAny<CancellationToken>()))
//             .ThrowsAsync(new MovieNotFoundException("Not found"));
//
//         mockProvider2
//             .Setup(p => p.SearchByToken(It.IsAny<string>(), It.IsAny<CancellationToken>()))
//             .ReturnsAsync(successfulMovie);
//
//         var service = new MovieSearchService(new[] { mockProvider1.Object, mockProvider2.Object });
//
//         // Act
//         var result = await service.SearchByToken(successfulMovie.Title);
//
//         // Assert
//         result.Should().BeEquivalentTo(successfulMovie);
//     }
//
//     [Theory, AutoData]
//     public async Task SearchByToken_ThrowsException_WithAllProviderErrors(string searchToken)
//     {
//         // Arrange
//         var mockProvider1 = new Mock<IMovieSearchPort>();
//         var mockProvider2 = new Mock<IMovieSearchPort>();
//
//         mockProvider1
//             .Setup(p => p.SearchByToken(It.IsAny<string>(), It.IsAny<CancellationToken>()))
//             .ThrowsAsync(new MovieNotFoundException("Provider1 error"));
//
//         mockProvider2
//             .Setup(p => p.SearchByToken(It.IsAny<string>(), It.IsAny<CancellationToken>()))
//             .ThrowsAsync(new MovieNotFoundException("Provider2 error"));
//
//         var service = new MovieSearchService(new[] { mockProvider1.Object, mockProvider2.Object });
//
//         // Act & Assert
//         var ex = await Assert.ThrowsAsync<MovieNotFoundException>(() => service.SearchByToken(searchToken));
//         ex.Message.Should().Contain("Provider1 error");
//         ex.Message.Should().Contain("Provider2 error");
//     }
// }
