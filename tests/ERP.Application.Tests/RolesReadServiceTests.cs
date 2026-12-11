using System;
using System.Collections.Generic;
using System.Security;
using ERP.Application.Modules.MasterData.Rol;
using ERP.Application.Modules.MasterData.Rol.Repository;
using ERP.Application.Modules.MasterData.Rol.Service;
using ERP.Domain.Interfaces.Authentication;
using Moq;
using Xunit;

namespace ERP.Application.Tests.Services
{
    public class RolesReadServiceTests
    {
        private readonly Mock<ISessionContext> _mockSessionContext;
        private readonly Mock<IRolesReadRepository> _mockRolReadRepository;
        private readonly RolesReadService _rolesService;

        public RolesReadServiceTests()
        {
            _mockSessionContext = new Mock<ISessionContext>();
            _mockRolReadRepository = new Mock<IRolesReadRepository>();

            // Por defecto, simulamos que el usuario SÍ está autenticado
            _mockSessionContext.Setup(s => s.IsAuthenticated).Returns(true);

            _rolesService = new RolesReadService(_mockSessionContext.Object, _mockRolReadRepository.Object);
        }

        [Fact]
        public void Constructor_WhenSessionContextIsNull_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new RolesReadService(null!, _mockRolReadRepository.Object));
        }

        [Fact]
        public void Constructor_WhenRolReadRepositoryIsNull_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new RolesReadService(_mockSessionContext.Object, null!));
        }

        [Fact]
        public void SearchRoles_WhenUserIsNotAuthenticated_ShouldThrowUnauthorizedAccessException()
        {
            // Arrange: Cambiamos el mock para simular usuario no autenticado
            _mockSessionContext.Setup(s => s.IsAuthenticated).Returns(false);
            var filter = new RolesFilterDto(0,"test","descrpcion");

            // Act & Assert
            var exception = Assert.Throws<UnauthorizedAccessException>(() => _rolesService.SearchRoles(filter));
            Assert.Equal("El usuario no tiene permisos para acceder a este área, contacte con el Administrador del sistema.", exception.Message);

            // Verificamos que NUNCA se llegó a consultar la base de datos
            _mockRolReadRepository.Verify(r => r.Search(It.IsAny<RolesFilterDto>()), Times.Never);
        }

        [Fact]
        public void SearchRoles_WhenUserIsAuthenticated_ShouldCallRepositoryAndReturnRolesList()
        {
            // Arrange
            var filter = new RolesFilterDto(1,"ADMIN","description");
            var expectedRoles = new List<RolesDto>
            {
                // Nota: Ajusta los parámetros del constructor de RolesDto según cómo los tengas definidos
                new RolesDto(2,"ADMIN","description", true, false),
                new RolesDto(3,"ADMIN","description", true, true)
            };

            _mockRolReadRepository
                .Setup(r => r.Search(filter))
                .Returns(expectedRoles);

            // Act
            List<RolesDto> result = _rolesService.SearchRoles(filter);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Same(expectedRoles, result);

            // Verificamos que se llamó al repositorio exactamente 1 vez con ese filtro
            _mockRolReadRepository.Verify(r => r.Search(filter), Times.Once);
        }
    }
}
