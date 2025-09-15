using NUnit.Framework.Legacy;
using NUnit;
using NUnit.Framework;
using Moq;
using System.Web.Mvc;
using ECommerce.Controllers;
using ECommerce.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Routing;
using System.Security.Principal;
namespace ECommerce_Tests
{
    [TestFixture]
    public class AdminController_Tests
    {
        [Test]
        public void Activation_TogglesUserStatusAndRedirects()
        {
            // Arrange
            var user = new User { UserId = 1, Username = "testuser", IsActive = false };

            var mockContext = new Mock<majorprojectEntities>();
            mockContext.Setup(c => c.Users.Find(1)).Returns(user);
            mockContext.Setup(c => c.SaveChanges()).Verifiable();

            var controller = new AdminController(mockContext.Object);

            // Act
            var result = controller.Activation(1) as RedirectToRouteResult;

            // Assert
            ClassicAssert.IsTrue(user.IsActive); // Status toggled
            mockContext.Verify(c => c.SaveChanges(), Times.Once);
            ClassicAssert.AreEqual("ManageUsers", result.RouteValues["action"]);
        }

    }
}