using System.Xml;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
	public void OnApplicationQuit()
	{
		Save();
	}

	private void Save()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateElement("player");
		xmlDocument.AppendChild(xmlNode);
		XmlNode xmlNode2 = xmlDocument.CreateElement("firstName");
		XmlNode xmlNode3 = xmlDocument.CreateElement("surname");
		XmlNode xmlNode4 = xmlDocument.CreateElement("fullName");
		XmlNode xmlNode5 = xmlDocument.CreateElement("gender");
		XmlNode xmlNode6 = xmlDocument.CreateElement("age");
		XmlNode xmlNode7 = xmlDocument.CreateElement("health");
		XmlNode xmlNode8 = xmlDocument.CreateElement("nationality");
		XmlNode xmlNode9 = xmlDocument.CreateElement("happiness");
		xmlNode2.InnerText = You.instance.firstName;
		xmlNode3.InnerText = You.instance.surname;
		xmlNode4.InnerText = You.instance.fullName;
		xmlNode5.InnerText = You.instance.gender;
		xmlNode6.InnerText = You.instance.age.ToString();
		xmlNode7.InnerText = You.instance.health.ToString();
		xmlNode8.InnerText = You.instance.nationality;
		xmlNode9.InnerText = You.instance.happiness.ToString();
		xmlNode.AppendChild(xmlNode2);
		xmlNode.AppendChild(xmlNode3);
		xmlNode.AppendChild(xmlNode4);
		xmlNode.AppendChild(xmlNode5);
		xmlNode.AppendChild(xmlNode6);
		xmlNode.AppendChild(xmlNode7);
		xmlNode.AppendChild(xmlNode8);
		xmlNode.AppendChild(xmlNode9);
		if (You.instance.illnesses.Count > 0)
		{
			XmlNode xmlNode10 = xmlDocument.CreateElement("illnesses");
			xmlDocument.AppendChild(xmlNode);
			foreach (IllnessHandler.Illness illness in You.instance.illnesses)
			{
				XmlNode newChild = xmlDocument.CreateElement("illness");
				XmlNode xmlNode11 = xmlDocument.CreateElement("name");
				XmlNode xmlNode12 = xmlDocument.CreateElement("ageContracted");
				XmlNode xmlNode13 = xmlDocument.CreateElement("minDuration");
				XmlNode xmlNode14 = xmlDocument.CreateElement("maxDuration");
				XmlNode xmlNode15 = xmlDocument.CreateElement("endAge");
				xmlNode10.AppendChild(newChild);
			}
		}
		xmlDocument.Save(Application.persistentDataPath + "/" + You.instance.fullName + ".xml");
	}
}
