class TinyXmlReader
{
 
	private var xmlString = "";
	private var idx = 0;
	 
	function TinyXmlReader(aXmlString : String)
	{
		xmlString = aXmlString;
	}
	 
	var tagName = "";
	var isOpeningTag = false;
	var content = "";
	 
	function Read() : boolean
	{
		idx = xmlString.IndexOf("<", idx);
		if (idx == -1)
		{
			return false;
		}
		++idx;
	 
		var endOfTag = xmlString.IndexOf(">", idx);
		if (endOfTag == -1)
		{
			return false;
		}
	 
		tagName = xmlString.Substring(idx, endOfTag-idx);
	 
		idx = endOfTag;
	 
		// check if a closing tag
		if (tagName.StartsWith("/"))
		{
			isOpeningTag = false;
			tagName = tagName.Remove(0, 1); // remove the slash
		}
		else
		{
			isOpeningTag = true;
		}
	 
		// if an opening tag, get the content
		if (isOpeningTag)
		{
			var startOfCloseTag = xmlString.IndexOf("<", idx);
			content = xmlString.Substring(idx+1, startOfCloseTag-idx-1);
			content = content.Trim();
		}
	 
		return true;
	}
	 
	// returns false when the endingTag is encountered
	function Read(endingTag : String) : boolean
	{
		var retVal = Read();
		if (tagName == endingTag && !isOpeningTag)
		{
			retVal = false;
		}
		return retVal;
	}
	/*
	// returns false when the endingTag is encountered
	function Write(oldVal : String, newVal : String, tagName : String, xmlFile : String)
	{
		var fullTag : String = "<" + tagName.Trim() + ">";		
		if (System.IO.File.Exists(Application.persistentDataPath + xmlFile)){
			var xmlText = System.IO.File.ReadAllText(Application.persistentDataPath + xmlFile);
			xmlText = xmlText.Replace(fullTag + oldVal, fullTag + newVal);
			xmlText = xmlText.Trim();
			System.IO.File.WriteAllText(Application.persistentDataPath + xmlFile, xmlText);
		}
	}
	*/
}