using System;

namespace ERP.Infrastructure.Services.Interfaces;
public interface IAppXmlReader
{
    string GetValueByKey(string keyToSearch);

}
