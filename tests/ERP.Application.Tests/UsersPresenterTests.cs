using System;
using System.Collections.Generic;
using ERP.Application.Common;
using ERP.Application.Modules.Rol;
using ERP.Application.Modules.Rol.Service;
using ERP.Application.Modules.Users;
using ERP.Application.Modules.Users.Service;
using ERP.Domain.Interfaces.Authentication;
using ERP.Views.Presenter.Modules.Users;
using Moq;
using Xunit;

namespace ERP.Application.Tests.Presenter
{
    public class UsersPresenterTests
    {
        private readonly Mock<IUsersView> _mockView;
        private readonly Mock<ISessionContext> _mockSessionContext;
        private readonly Mock<IUserWriteService> _mockWriteService;
        private readonly Mock<IUserReadService> _mockReadService;
        private readonly Mock<IRolesReadService> _mockRolesService;

        public UsersPresenterTests()
        {
            _mockView = new Mock<IUsersView>();
            _mockSessionContext = new Mock<ISessionContext>();
            _mockWriteService = new Mock<IUserWriteService>();
            _mockReadService = new Mock<IUserReadService>();
            _mockRolesService = new Mock<IRolesReadService>();
        }

        private UsersPresenter CreatePresenter() => new UsersPresenter(
            _mockView.Object,
            _mockSessionContext.Object,
            _mockWriteService.Object,
            _mockReadService.Object,
            _mockRolesService.Object);

        #region Constructor Tests

        [Fact]
        public void Constructor_WhenViewIsNull_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new UsersPresenter(
                null!, _mockSessionContext.Object, _mockWriteService.Object, _mockReadService.Object, _mockRolesService.Object));
        }

        [Fact]
        public void Constructor_WhenSessionContextIsNull_ShouldThrowUnauthorizedAccessException()
        {
            Assert.Throws<UnauthorizedAccessException>(() => new UsersPresenter(
                _mockView.Object, null!, _mockWriteService.Object, _mockReadService.Object, _mockRolesService.Object));
        }

        [Fact]
        public void Constructor_WhenWriteServiceIsNull_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new UsersPresenter(
                _mockView.Object, _mockSessionContext.Object, null!, _mockReadService.Object, _mockRolesService.Object));
        }

        [Fact]
        public void Constructor_WhenReadServiceIsNull_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new UsersPresenter(
                _mockView.Object, _mockSessionContext.Object, _mockWriteService.Object, null!, _mockRolesService.Object));
        }

        [Fact]
        public void Constructor_WhenRolesServiceIsNull_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new UsersPresenter(
                _mockView.Object, _mockSessionContext.Object, _mockWriteService.Object, _mockReadService.Object, null!));
        }

        #endregion

        #region View Lifecycle & Filter Tests

        [Fact]
        public void ViewLoaded_ShouldLoadUsersAndRolesIntoView()
        {
            // Arrange
            var presenter = CreatePresenter();
            var usersList = new List<UserDto>();
            var rolesList = new List<RolesDto>();

            _mockReadService.Setup(s => s.SearchUsers(It.IsAny<UserFilterDto>())).Returns(usersList);
            _mockRolesService.Setup(s => s.SearchRoles(It.IsAny<RolesFilterDto>())).Returns(rolesList);

            // Act
            _mockView.Raise(v => v.ViewLoaded += null, EventArgs.Empty);

            // Assert
            _mockView.Verify(v => v.SetUsers(usersList), Times.Once);
            _mockView.Verify(v => v.SetRoles(rolesList), Times.Once);
        }

        [Fact]
        public void ApplyFilterClick_ShouldSearchWithTrimmedSurnameAndSetUsers()
        {
            // Arrange
            var presenter = CreatePresenter();
            _mockView.Setup(v => v.FilterActive).Returns(true);
            _mockView.Setup(v => v.FilterSurname).Returns("  Pérez  ");

            var filteredList = new List<UserDto>();
            _mockReadService.Setup(s => s.SearchUsers(It.IsAny<UserFilterDto>())).Returns(filteredList);

            // Act
            _mockView.Raise(v => v.ApplyFilterClick += null, EventArgs.Empty);

            // Assert
            _mockReadService.Verify(s => s.SearchUsers(
                It.Is<UserFilterDto>(f => f.IsActive == true && f.Surname == "Pérez")), Times.Once);
            _mockView.Verify(v => v.SetUsers(filteredList), Times.Once);
        }

        [Fact]
        public void ViewClosed_ShouldUnsubscribeEvents_SoSubsequentClicksDoNothing()
        {
            // Arrange
            var presenter = CreatePresenter();
            _mockView.Raise(v => v.ViewClosed += null, EventArgs.Empty);

            // Act: Intentamos disparar eventos después de cerrar la vista
            _mockView.Raise(v => v.ViewLoaded += null, EventArgs.Empty);
            _mockView.Raise(v => v.ApplyFilterClick += null, EventArgs.Empty);

            // Assert: Los servicios nunca deben ser llamados
            _mockReadService.Verify(s => s.SearchUsers(It.IsAny<UserFilterDto>()), Times.Never);
        }

        #endregion

        #region SaveClick Tests

        [Fact]
        public void SaveClick_WhenUserIdIsZero_ShouldCallInsertUser()
        {
            // Arrange
            var presenter = CreatePresenter();
            SetupValidViewFields(userId: 0);
            _mockWriteService.Setup(s => s.InsertUser(It.IsAny<UserDto>()))
                .Returns(OperationResult.Success()); // Ajusta si tu factory de éxito tiene otro nombre

            // Act
            _mockView.Raise(v => v.SaveClick += null, EventArgs.Empty);

            // Assert
            _mockWriteService.Verify(s => s.InsertUser(It.Is<UserDto>(u => u.Id == 0 && u.Name == "Juan")), Times.Once);
            _mockWriteService.Verify(s => s.UpdateUser(It.IsAny<UserDto>()), Times.Never);
            _mockView.Verify(v => v.DisplayErrors(It.IsAny<List<string>>()), Times.Never);
        }

        [Fact]
        public void SaveClick_WhenUserIdIsGreaterThanZero_ShouldCallUpdateUser()
        {
            // Arrange
            var presenter = CreatePresenter();
            SetupValidViewFields(userId: 5);
            _mockWriteService.Setup(s => s.UpdateUser(It.IsAny<UserDto>()))
                .Returns(OperationResult.Success());

            // Act
            _mockView.Raise(v => v.SaveClick += null, EventArgs.Empty);

            // Assert
            _mockWriteService.Verify(s => s.UpdateUser(It.Is<UserDto>(u => u.Id == 5)), Times.Once);
            _mockWriteService.Verify(s => s.InsertUser(It.IsAny<UserDto>()), Times.Never);
            _mockView.Verify(v => v.DisplayErrors(It.IsAny<List<string>>()), Times.Never);
        }

        [Fact]
        public void SaveClick_WhenServiceReturnsFailure_ShouldDisplayErrors()
        {
            // Arrange
            var presenter = CreatePresenter();
            SetupValidViewFields(userId: 0);
            var errors = new List<string> { "El DNI ya existe" };
            _mockWriteService.Setup(s => s.InsertUser(It.IsAny<UserDto>()))
                .Returns(OperationResult.Failure(errors)); // Ajusta si tu factory de error tiene otra firma

            // Act
            _mockView.Raise(v => v.SaveClick += null, EventArgs.Empty);

            // Assert
            _mockView.Verify(v => v.DisplayErrors(errors), Times.Once);
        }

        [Fact]
        public void SaveClick_WhenServiceThrowsException_ShouldCatchAndDisplayUnexpectedError()
        {
            // Arrange
            var presenter = CreatePresenter();
            SetupValidViewFields(userId: 0);
            _mockWriteService.Setup(s => s.InsertUser(It.IsAny<UserDto>()))
                .Throws(new InvalidOperationException("Fallo de conexión"));

            // Act
            _mockView.Raise(v => v.SaveClick += null, EventArgs.Empty);

            // Assert
            _mockView.Verify(v => v.DisplayErrors(
                It.Is<List<string>>(list => list.Count == 1 && list[0].Contains("Error inesperado: Fallo de conexión"))), Times.Once);
        }

        #endregion

        #region DeleteClick Tests

        [Fact]
        public void DeleteClick_WhenSuccessful_ShouldNotDisplayErrors()
        {
            // Arrange
            var presenter = CreatePresenter();
            SetupValidViewFields(userId: 10);
            _mockWriteService.Setup(s => s.DeleteUser(It.IsAny<UserDto>()))
                .Returns(OperationResult.Success());

            // Act
            _mockView.Raise(v => v.DeleteClick += null, EventArgs.Empty);

            // Assert
            _mockWriteService.Verify(s => s.DeleteUser(It.Is<UserDto>(u => u.Id == 10)), Times.Once);
            _mockView.Verify(v => v.DisplayErrors(It.IsAny<List<string>>()), Times.Never);
        }

        [Fact]
        public void DeleteClick_WhenServiceThrowsException_ShouldCatchAndDisplayUnexpectedError()
        {
            // Arrange
            var presenter = CreatePresenter();
            SetupValidViewFields(userId: 10);
            _mockWriteService.Setup(s => s.DeleteUser(It.IsAny<UserDto>()))
                .Throws(new Exception("Error al eliminar"));

            // Act
            _mockView.Raise(v => v.DeleteClick += null, EventArgs.Empty);

            // Assert
            _mockView.Verify(v => v.DisplayErrors(
                It.Is<List<string>>(list => list.Count == 1 && list[0].Contains("Error inesperado: Error al eliminar"))), Times.Once);
        }

        #endregion

        private void SetupValidViewFields(long userId)
        {
            _mockView.Setup(v => v.UserId).Returns(userId);
            _mockView.Setup(v => v.User_Name).Returns("  Juan  ");
            _mockView.Setup(v => v.Surname).Returns("  Gómez  ");
            _mockView.Setup(v => v.Address).Returns("  Calle Falsa 123  ");
            _mockView.Setup(v => v.CountryIdentity).Returns("  12345678Z  ");
            _mockView.Setup(v => v.SelectedRoleId).Returns(1);
            _mockView.Setup(v => v.IsActive).Returns(true);
        }
    }
}