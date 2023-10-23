using System.Threading;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using MySiteShared.Controllers;
using MySiteShared.Models.Requests;
using MySiteWebApi.Application.Handlers.Commands;
using NUnit.Framework;

namespace MySiteShared.Tests.Controllers
{
	[TestFixture]
    public class EmailControllerTests
    {
        private Mock<IMediator> _mediatorServiceMock;

        private EmailController _emailController;
        
        [SetUp]
        public void SetUp()
        {
			_mediatorServiceMock = new Mock<IMediator>();
            
            _emailController = new EmailController(_mediatorServiceMock.Object);
        }

        [Test]
        public void EmailController_SendEmail_ReturnsOkResponse()
        {
			_mediatorServiceMock.Setup(x => x.Send(It.IsAny<SendEmailCommand>(), It.IsAny<CancellationToken>()));

            var result = _emailController.Send(new EmailRequest
            {
                Email = "test@wp.pl",
                Message = "test",
                Name = "test"
            });

            result.Should().BeOfType<OkResult>();
        }
        
        [Test]
        public void EmailController_SendEmail_ReturnsBadRequest()
        {
			_mediatorServiceMock.Setup(x => x.Send(It.IsAny<SendEmailCommand>(), It.IsAny<CancellationToken>()));

			var result = _emailController.Send(new EmailRequest
            {
                Email = "test@wp.pl",
                Message = "test",
                Name = "test"
            });

            result.Should().BeOfType<BadRequestObjectResult>();
        }
    }
}