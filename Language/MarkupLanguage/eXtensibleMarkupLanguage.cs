using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Language.MarkupLanguage
{

    /// <summary>
    /// Static helper methods for XML IO.
    /// </summary>
    public class eXtensibleMarkupLanguage
    {

        //Create Generic Xml
        //Load Generic Xml
        //Add To Particular Child Nodes
        //Create an Generic Object 
        //Create an Generic Object with Regex
        //Create an Generic Object for Html
        public XmlDocument _XmlDocument { get; set; }
        public string _Document { get; set; }
        public string _Path { get; set; }
        public eXtensibleMarkupLanguage()
        {
            _XmlDocument = new XmlDocument();
            _Document = null;
            _Path = null;
        }
        public eXtensibleMarkupLanguage(string doc_path)
        {
            if (doc_path is XmlDocument)
            {
                _XmlDocument.Load(doc_path);
            }
            else if (doc_path is Path)
            {
                _Path = doc_path;
                _Document = File.ReadAllText(_Path);
            }
        }
        string Serialize(object obj)
        {
            // Serializzazione.
            string doc = "";
            XmlSerializer xmls = new XmlSerializer(typeof(object));
            using (StringWriter sw = new StringWriter())
            {
                using (XmlWriter xmlw = XmlWriter.Create(sw))
                {
                    xmls.Serialize(xmlw, obj);
                }
                doc = sw.ToString();
            }

            // Output.
            return doc;
        }
        object Deserialize(string file)
        {
            // Creazione di un oggetto.
            object details = new object();

            // Deserializzazione.
            XmlSerializer xmls = new XmlSerializer(typeof(object));
            using (TextReader tr = new StreamReader(@file))
            {
                details = (object)xmls.Deserialize(tr);
            }

            //output
            return details;
        }
        
        private void I(string doc)
        {
            // Create an XML reader for this file.
            using (XmlReader reader = XmlReader.Create(doc))
            {
                while (reader.Read())
                {
                    // Only detect start elements.
                    if (reader.IsStartElement())
                    {
                        // Get element name and switch on it.
                        switch (reader.Name)
                        {
                            case "tag":
                                // Detect this element.
                                Console.WriteLine("Start <perls> element.");
                                break;
                            case "article":
                                // Detect this article element.
                                Console.WriteLine("Start <article> element.");
                                // Search for the attribute name on this current node.
                                string attribute = reader["name"];
                                if (attribute != null)
                                {
                                    Console.WriteLine("  Has attribute name: " + attribute);
                                }
                                // Next read will contain text.
                                if (reader.Read())
                                {
                                    Console.WriteLine("  Text node: " + reader.Value.Trim());
                                }
                                break;
                        }
                    }
                }
            }
        }
               
        private void IdentificationNode(XmlNode node)
        {
            if (node is XmlNode)
            {
                Console.Write("\nThe node: <{0}>\t", node.Name);
                if (node.ChildNodes != null)
                {
                    if ((node.Attributes != null))
                    {
                        XmlAttributeCollection attributes = node.Attributes;
                        Console.Write("\n\t\t\tHave {0,7} child and {1,10} Attribute:\t", node.ChildNodes.Count, node.Attributes.Count);
                        foreach (XmlAttribute a in attributes)
                        {
                            Console.Write("{0}='{1}'\t", a.Name, a.Value);
                        }
                    }
                    foreach (XmlNode n in node)
                    {
                        IdentificationNode(n);
                    }
                }
            }
        }
        public string FindingInNode(XmlNode node, string TargetTag, string TargetAttribute)
        {
            int ResultFinding = 0;
            if (node is XmlNode)
            {
                Console.Write("\nThe node: <{0}>\t", node.Name);
                if (node.ChildNodes != null)
                {
                    if ((node.Attributes != null))
                    {
                        XmlAttributeCollection attributes = node.Attributes;
                        Console.Write("\n\t\t\tHave {0,7} child and {1,10} Attribute:\t", node.ChildNodes.Count, node.Attributes.Count);
                        foreach (XmlAttribute a in attributes)
                        {
                            if ((a.Name.ToString() == TargetTag) && (a.Value.ToString() == TargetAttribute))
                            {
                                Console.Write("{0}='{1}'\t", a.Name, a.Value);
                                ResultFinding = 1;
                                break;
                            }
                        }
                    }
                    if (ResultFinding == 1)
                    {
                        foreach (XmlNode n in node)
                        {
                            FindingInNode(n, TargetTag, TargetAttribute);
                        }
                    }
                }
            }
            return node.InnerText.ToString();
        }
        private static void ExamineNode(XmlNode node, String parentPath)
        {
            String nodePath = parentPath + "/" + node.Name;
            //Console.WriteLine(node.Name);

            Console.WriteLine(nodePath);

            if (node is XmlNode)
            {
                foreach (XmlNode childNode in node.ChildNodes)
                {
                    ExamineNode(childNode, nodePath);
                }
            }
        }
        
        public void ReadXML(string path)
        {
            XmlDocument _xdoc = new XmlDocument();
            _xdoc.LoadXml(path);
            Recursivly(_xdoc);

            void Recursivly(XmlNode xnode)
            {
                foreach (XmlNode node in xnode.ChildNodes)
                {
                    if (node is XmlNode)
                    {
                        //Console.Write("The node's name: <{0}>\t", node.Name);
                        if (node.ChildNodes != null)
                        {
                            if ((node.Attributes != null))
                            {
                                XmlAttributeCollection attributeCollection = node.Attributes;
                                //Console.Write("\n\t\t\tHave {0,7} child and {1,10} Attribute:\t", node.ChildNodes.Count, node.Attributes.Count);
                                foreach (XmlAttribute a in attributeCollection)
                                {
                                    //Console.Write("{0}=\"{1}\"\t", a.Name, a.Value);
                                }
                            }
                            else
                            {
                                //Console.Write("Not have Attribute");
                            }
                            foreach (XmlNode xn in node)
                            {
                                Recursivly(xn);
                            }
                        }
                        else
                        {
                            //Console.Write("Not have ChildNodes"); 
                        }
                    }
                    else
                    {  //Console.Write("Not Node"); }
                    }
                }
            }

        }

        public void ReadingXmlReader(string xdoc)
        {
            XmlReader xml = null;
            do
            {

                Console.WriteLine("Layout:\n");
                xml = XmlReader.Create(xdoc);
                xml.Read();
                Console.WriteLine(xml.Value);
                xml.MoveToFirstAttribute();
                if (xml.HasAttributes == true)
                {
                    for (int i = 0; i < xml.AttributeCount; i++)
                    {
                        xml.GetAttribute(i);
                        xml.ReadAttributeValue();
                        Console.WriteLine(xml.Value);

                        xml.MoveToNextAttribute();
                    }
                    if (xml.IsStartElement() == true)
                    {

                    }
                    if (!xml.IsEmptyElement)
                    {
                        xml.ReadElementString();
                        Console.WriteLine(xml.Value);

                    }
                    else continue;
                }
                xml.ReadEndElement();
            }
            while (xml.EOF == false);


            xml.Close();
            xml.Dispose();
        }

        public string GetXPathToNode(XmlNode node)
        {
            if (node.NodeType == XmlNodeType.Attribute)
            {
                // attributes have an OwnerElement, not a ParentNode; also they have             
                // to be matched by name, not found by position             
                return String.Format("{0}/@{1}", GetXPathToNode(((XmlAttribute)node).OwnerElement), node.Name);
            }
            if (node.ParentNode == null)
            {
                // the only node with no parent is the root node, which has no path
                return "";
            }

            // Get the Index
            int indexInParent = 1;
            XmlNode siblingNode = node.PreviousSibling;
            // Loop thru all Siblings
            while (siblingNode != null)
            {
                // Increase the Index if the Sibling has the same Name
                if (siblingNode.Name == node.Name)
                {
                    indexInParent++;
                }
                siblingNode = siblingNode.PreviousSibling;
            }

            // the path to a node is the path to its parent, plus "/node()[n]", where n is its position among its siblings.         
            return String.Format("{0}/{1}[{2}]", GetXPathToNode(node.ParentNode), node.Name, indexInParent);
        }

        public string FindXPath(XmlNode node)
        {
            StringBuilder builder = new StringBuilder();
            while (node != null)
            {
                switch (node.NodeType)
                {
                    case XmlNodeType.Attribute:
                        builder.Insert(0, "/@" + node.Name);
                        node = ((XmlAttribute)node).OwnerElement;
                        break;
                    case XmlNodeType.Element:
                        int index = FindElementIndex((XmlElement)node);
                        builder.Insert(0, "/" + node.Name + "[" + index + "]");
                        node = node.ParentNode;
                        break;
                    case XmlNodeType.Document:
                        return builder.ToString();
                    default:
                        throw new ArgumentException("Only elements and attributes are supported");
                }
            }
            throw new ArgumentException("Node was not in a document");
        }

        public XmlNodeList FindNodeOfBy(string nametag)
        {
            XmlNodeList xmlNodes = null;
            xmlNodes = _XmlDocument.FirstChild.SelectNodes("//" + nametag);
            return xmlNodes;
        }
        public XmlNodeList FindNodeOfBy(string nametag, string nameattr)
        {
            XmlNodeList xmlNodes = null;
            xmlNodes = _XmlDocument.FirstChild.SelectNodes("//" + nametag + "[@" + nameattr + "]");
            return xmlNodes;
        }
        public XmlNode FindNodeOfBy(string nametag, string nameattr, string valueattr)
        {
            XmlNode xmlNode = null;
            foreach (XmlNode node in FindNodeOfBy(_XmlDocument, nametag, nameattr))
            {
                if (valueattr != null)
                {
                    if (node.Attributes != null && node.Attributes[nameattr].Value == valueattr)
                        xmlNode = node.CloneNode(true);
                }
                else
                {
                    if (node.Attributes != null && node.Attributes[nameattr].Value != null)
                        xmlNode = node.CloneNode(true);
                }
            }
            return xmlNode;
        }
        
        public XmlNodeList FindNodeOfBy(XmlDocument xmlDoc, string nametag)
        {
            XmlNodeList xmlNodes = null;
            xmlNodes = xmlDoc.FirstChild.SelectNodes("//" + nametag);
            return xmlNodes;
        }
        public static XmlNodeList FindNodeOfBy(XmlDocument xmlDoc, string nametag, string nameattr)
        {
            XmlNodeList xmlNodes = null;
            xmlNodes = xmlDoc.FirstChild.SelectNodes("//" + nametag + "[@" + nameattr + "]");
            return xmlNodes;
        }
        public static XmlNode FindNodeOfBy(XmlDocument xmlDoc, string nametag, string nameattr, string valueattr)
        {
            XmlNode xmlNode = null;
            foreach (XmlNode node in FindNodeOfBy(xmlDoc, nametag, nameattr))
            {
                if (valueattr != null)
                {
                    if (node.Attributes != null && node.Attributes[nameattr].Value == valueattr)
                        xmlNode = node.CloneNode(true);
                }
                else
                {
                    if (node.Attributes != null && node.Attributes[nameattr].Value != null)
                        xmlNode = node.CloneNode(true);
                }
            }
            return xmlNode;
        }
        
        public int FindElementIndex(XmlElement element)
        {
            XmlNode parentNode = element.ParentNode;
            if (parentNode is XmlDocument)
            {
                return 1;
            }
            XmlElement parent = (XmlElement)parentNode;
            int index = 1;
            foreach (XmlNode candidate in parent.ChildNodes)
            {
                if (candidate is XmlElement && candidate.Name == element.Name)
                {
                    if (candidate == element)
                    {
                        return index;
                    }
                    index++;
                }
            }
            throw new ArgumentException("Couldn't find element within parent");
        }
        
        public string GetAttributeText(XmlNode inXmlNode, string name)
        {
            XmlAttribute attr = (inXmlNode.Attributes == null ? null : inXmlNode.Attributes[name]);
            return attr == null ? null : attr.Value;
        }

        public string EncodingPage(string page)
        {
            //byte[] encodedString = Encoding.UTF8.GetBytes(page);                          // Encode the XML string in a UTF-8 byte array
            //MemoryStream ms = new MemoryStream(encodedString);
            MemoryStream ms = new MemoryStream((byte[])Encoding.UTF8.GetBytes(page));       // Put the byte array into a stream and rewind it to the beginning
            ms.Flush();
            ms.Position = 0;

            return ms.ToString();
        }
         #region Public Static Methods [Low-level XML Parsing]

        /// <summary>
        /// Read from the XmlReader until we encounter an element. If the name doesn't match
        /// elemName then throw an exception, else return normally.
        /// 
        /// </summary>
        public static void MoveToElement(XmlReader xr, bool skipCurrent, string elemName)
        {
            string localName = MoveToElement(xr, skipCurrent);
            if (localName != elemName)
            {   // No element or unexpected element.
                throw new InvalidDataException("Expected element [{elemName}], encountered [{localName}]");
            }
        }

        /// <summary>
        /// Read from the XmlReader until we encounter an element. 
        /// Return the Local name of the element or null if no element was found before 
        /// the end of the input.
        /// </summary>
        public static string MoveToElement(XmlReader xr, bool skipCurrent)
        {
            // Optionally skip the current node.
            if (skipCurrent)
            {
                if (!xr.Read())
                {   // EOF.
                    return null;
                }
            }

            // Keep reading until we encounter an element.
            do
            {
                if (XmlNodeType.Element == xr.NodeType)
                {
                    return xr.LocalName;
                }
            } while (xr.Read());

            // No element encountered.
            return null;
        }

        /// <summary>
        /// Read the named attribute and parse its string value as an integer.
        /// </summary>
        public static int ReadAttributeAsInt(XmlReader xr, string attrName)
        {
            string valStr = xr.GetAttribute(attrName);
            return int.Parse(valStr, NumberFormatInfo.InvariantInfo);
        }

        /// <summary>
        /// Read the named attribute and parse its string value as a uint.
        /// </summary>
        public static uint ReadAttributeAsUInt(XmlReader xr, string attrName)
        {
            string valStr = xr.GetAttribute(attrName);
            return uint.Parse(valStr, NumberFormatInfo.InvariantInfo);
        }

        /// <summary>
        /// Read the named attribute and parse its string value as a double.
        /// </summary>
        public static double ReadAttributeAsDouble(XmlReader xr, string attrName)
        {
            string valStr = xr.GetAttribute(attrName);
            return double.Parse(valStr, NumberFormatInfo.InvariantInfo);
        }

        /// <summary>
        /// Read the named attribute and parse its string value as an array of doubles.
        /// </summary>
        public static double[] ReadAttributeAsDoubleArray(XmlReader xr, string attrName)
        {
            string valStr = xr.GetAttribute(attrName);
            if (string.IsNullOrEmpty(valStr))
            {
                return null;
            }

            // Parse comma separated values.
            string[] strArr = valStr.Split(',');
            double[] dblArr = new double[strArr.Length];
            for (int i = 0; i < strArr.Length; i++)
            {
                dblArr[i] = double.Parse(strArr[i], NumberFormatInfo.InvariantInfo);
            }
            return dblArr;
        }

        /// <summary>
        /// Writes a double array as a comma separated list of values.
        /// </summary>
        public static void WriteAttributeString(XmlWriter xw, string attrName, double[] arr)
        {
            if (null == arr || arr.Length == 0)
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(arr[0].ToString("R", NumberFormatInfo.InvariantInfo));
            for (int i = 1; i < arr.Length; i++)
            {
                sb.Append(',');
                sb.Append(arr[i].ToString("R", NumberFormatInfo.InvariantInfo));
            }
            xw.WriteAttributeString(attrName, sb.ToString());
        }

        #endregion
        public string GetPageFromUrl(string url)
        {
            WebResponse response = null;
            Stream stream = null;
            StreamReader reader = null;
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

                response = request.GetResponse();
                stream = response.GetResponseStream();

                if (!response.ContentType.ToLower().StartsWith("text/"))
                    return null;

                string buffer = "", line;

                reader = new StreamReader(stream);

                while ((line = reader.ReadLine()) != null)
                {
                    buffer += line + "\r\n";
                }

                return buffer;
            }
            catch (WebException e)
            {
                System.Console.WriteLine("Can't download:" + e);
                return null;
            }
            catch (IOException e)
            {
                System.Console.WriteLine("Can't download:" + e);
                return null;
            }
            finally
            {
                if (reader != null)
                    reader.Close();

                if (stream != null)
                    stream.Close();

                if (response != null)
                    response.Close();
            }
        }

        public string FindXPathTargeted(XmlNode node, string target)
        {
            if (IsPresent(node, target))
            {
                return FindXPath(node);
            }
            else
            {
                return null;
            }
        }

        public string[] ExtractAllAHref(XmlDocument document)
        {

            string[] hrefTags = new string[] { };
            foreach (XmlNode link in document.SelectNodes("//a[@href]"))
            {
                XmlAttribute att = link.Attributes["href"];
                hrefTags = new string[] { att.Value };
            }
            return hrefTags;
        }
        public void EncodingPage(XmlDocument xmlDocument, string xmlString, Encoding encoding = null)
        {

            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }

            // Encode the XML string in a byte array
            byte[] encodedString = encoding.GetBytes(xmlString);

            // Put the byte array into a stream and rewind it to the beginning
            using (var ms = new MemoryStream(encodedString))
            {
                ms.Flush();
                ms.Position = 0;

                // Build the XmlDocument from the MemorySteam of UTF-8 encoded bytes
                xmlDocument.Load(ms);
            }
        }
        // insert after node by path a new node
        //upload variable node
        public void InsertAt(XmlNode node, XmlNode insertingNode, int index = 0)
        {
            if (insertingNode == null)
                return;
            if (index < 0)
                index = 0;

            var childNodes = node.ChildNodes;
            var childrenCount = childNodes.Count;

            if (index >= childrenCount)
            {
                node.AppendChild(insertingNode);
                return;
            }

            var followingNode = childNodes[index];

            node.InsertBefore(insertingNode, followingNode);
        } // parentXmlNode.InsertAt(childXmlNode, 7); function

        public void MemorizeLayout(XmlDocument Doc)
        {
            var root = Doc.DocumentElement;
            RecurseNode(root, 0);

            void RecurseNode(XmlNode Node, int Level)
            {
                Console.WriteLine("{0}{1}", new string(' ', Level), Node.Name);

                if (Node.Attributes != null)
                    foreach (XmlAttribute attr in Node.Attributes)
                        Console.WriteLine("{0}{1}", new string(' ', Level), attr.Name);
                foreach (XmlNode child in Node.ChildNodes)
                    RecurseNode(child, Level + 1);
            }
        }
             
        public bool IsPresent(XmlNode node, string target)
        {
            bool found = false;
            if (node.InnerText.Contains(target))
            {
                found = true;
            }
            return found;
        }

    }

}
