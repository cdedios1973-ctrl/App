using System;
using System.Xml;
using ERP.Domain.Entity.AppConfig;
using ERP.Infrastructure.Services.Interfaces;

namespace ERP.Infrastructure.Services.Reader;

/// <summary>
/// Fixed usage: Return value of XML node.
/// </summary>
internal sealed class AppXmlReader : IAppXmlReader
{
    private const string MISSING_FILE   = "Config file cannot be found.";
    private const string MISSING_KEY    = "Key to search cannot be empty";
    private const string MISSING_VALUE  = "Key value is empty, verify config file";
    private readonly IStorageConfig _storageConfig;

    internal AppXmlReader(IStorageConfig storageConfig) 
    {
        this._storageConfig = storageConfig ?? throw new ArgumentNullException(nameof(storageConfig), MISSING_FILE);
    }
   
    public string GetValueByKey(string keyToSearch)
    {
        if (string.IsNullOrEmpty(keyToSearch))
            throw new ArgumentException(MISSING_KEY, keyToSearch);

        string xmlPath = this._storageConfig.LocalXMLPath;
        string fileName = Path.Combine(xmlPath, "config.xml");
        string value = string.Empty;

        if (File.Exists(fileName))
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(fileName);

            XmlNode? node = xmlDoc.SelectSingleNode($"//appSettings/add[@key='{keyToSearch}']");

            if (node == null)
                throw new KeyNotFoundException($"Key '{keyToSearch}' was not found in config file.");

            if (node.Attributes != null)
                value = GetAttributeValue(node.Attributes["value"]);
            else
                throw new ArgumentException(MISSING_VALUE);
        }
        else
            throw new FileNotFoundException(MISSING_FILE);

        return value;
    }

    private static string GetAttributeValue(XmlAttribute? attribute)
    {
        if (attribute == null)
            throw new ArgumentNullException(nameof(attribute));
        
        return attribute.Value;
    }

}
