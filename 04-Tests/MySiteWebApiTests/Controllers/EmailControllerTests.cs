using System;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using MySiteShared.Models.Email.Request;
using MySiteWebApi.Controllers;
using MySiteWebApi.Services.Interfaces;
using NUnit.Framework;

namespace MySiteWebApi.Tests.Controllers
{
    [TestFixture]
    public class EmailControllerTests
    {
        private Mock<IEmailService> _emailServiceMock;

        private EmailController _emailController;
        
        [SetUp]
        public void SetUp()
        {
            _emailServiceMock = new Mock<IEmailService>();
            
            _emailController = new EmailController(_emailServiceMock.Object);
        }

        [Test]
        public void EmailController_SendEmail_ReturnsOkResponse()
        {
            _emailServiceMock.Setup(x => x.Send(It.IsAny<EmailRequest>()));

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
            _emailServiceMock.Setup(x => x.Send(It.IsAny<EmailRequest>())).Throws<Exception>();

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