
/// <summary>
/// Creacion de confianza entre ensamblados
/// </summary>

using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ERP.Application")]
[assembly: InternalsVisibleTo("ERP.Infrastructure.Common")]
[assembly: InternalsVisibleTo("ERP.Application.Tests")]
//[assembly: InternalsVisibleTo("ERP.Application, PublicKey= Pendiente de Clave pública")]
