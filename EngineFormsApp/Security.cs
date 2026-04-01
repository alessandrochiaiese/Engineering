using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace IntelligencSecurity
{
    class creationapplication {
        //Dichiarazione di oggetti globali. Aggiungere il seguente codice al costruttore del form: Modificare le variabili di stringa per l'ambiente e le preferenze.

        // Declare CspParmeters and RsaCryptoServiceProvider
        // objects with global scope of your Form class.
        CspParameters cspp = new CspParameters();
        RSACryptoServiceProvider rsa;

        // Path variables for source, encryption, and
        // decryption folders. Must end with a backslash.
        const string EncrFolder = @"c:\Encrypt\";
        const string DecrFolder = @"c:\Decrypt\";
        const string SrcFolder = @"c:\docs\";

        // Public key file
        const string PubKeyFile = @"c:\encrypt\rsaPublicKey.txt";

        // Key container name for
        // private/public key value pair.
        const string keyName = "Key01";


        //Creazione di una chiave asimmetrica. Questa attività crea una chiave asimmetrica che crittografa e decrittografa la chiave Aes.Questa chiave era usata per crittografare il contenuto e visualizza il nome del contenitore di chiavi nel controllo etichetta. Aggiungere il codice seguente come gestore eventi Click per il pulsante Create Keys (buttonCreateAsmKeys_Click).
        private void buttonCreateAsmKeys()
        {
            // Stores a key pair in the key container.
            cspp.KeyContainerName = keyName;
            rsa = new RSACryptoServiceProvider(cspp);
            rsa.PersistKeyInCsp = true;
            if (rsa.PublicOnly == true)
                label1.Text = "Key: " + cspp.KeyContainerName + " - Public Only";
            else
                label1.Text = "Key: " + cspp.KeyContainerName + " - Full Key Pair";
        }

        //Crittografia di un file
        //Questa attività include due metodi: il metodo del gestore eventi per il Encrypt File pulsante(buttonEncryptFile_Click ) e il EncryptFile metodo.Il primo metodo visualizza una finestra di dialogo per la selezione di un file e passa il nome file al secondo metodo, che esegue la crittografia.
        //Il contenuto, la chiave e il vettore di inizializzazione (IV) crittografati vengono tutti salvati in un FileStream, a cui si fa riferimento come pacchetto di crittografia.
        //Il metodo EncryptFile esegue le operazioni seguenti:
        //Crea un algoritmo simmetrico Aes per crittografare il contenuto.
        //Crea un oggetto RSACryptoServiceProvider per crittografare la chiave Aes.
        //Usa un oggetto CryptoStream per leggere e crittografare FileStream del file di origine, in blocchi di byte, in un oggetto FileStream di destinazione per il file crittografato.
        //Determina le lunghezze della chiave e del vettore di inizializzazione (IV) crittografati e crea matrici di byte dei valori delle relative lunghezze.
        //Scrive la chiave, il vettore di inizializzazione (IV) e i valori delle relative lunghezze nel pacchetto di crittografia.
        //Il pacchetto di crittografia usa il seguente formato:
        //Lunghezza chiave, byte 0 - 3
        //Lunghezza vettore di inizializzazione, byte 4 - 7
        //Chiave crittografata
        //IV
        //Testo crittografato
        //È possibile usare le lunghezze della chiave e del vettore di inizializzazione (IV) per determinare i punti iniziali e lunghezze di tutte le parti del pacchetto di crittografia, che quindi può essere usato per decrittografare il file.
        //Aggiungere il codice seguente come gestore eventi Click per il pulsante Encrypt File (buttonEncryptFile_Click).
        private void buttonEncryptFile()
        {
            if (rsa == null)
            {
                MessageBox.Show("Key not set.");
            }
            else
            {

                // Display a dialog box to select a file to encrypt.
                openFileDialog1.InitialDirectory = SrcFolder;
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string fName = openFileDialog1.FileName;
                    if (fName != null)
                    {
                        FileInfo fInfo = new FileInfo(fName);
                        // Pass the file name without the path.
                        string name = fInfo.FullName;
                        EncryptFile(name);
                    }
                }
            }
        }

        //Aggiungere il metodo EncryptFile seguente al form.
        private void EncryptFile(string inFile)
        {

            // Create instance of Aes for
            // symmetric encryption of the data.
            Aes aes = Aes.Create();
            ICryptoTransform transform = aes.CreateEncryptor();

            // Use RSACryptoServiceProvider to
            // encrypt the AES key.
            // rsa is previously instantiated:
            //    rsa = new RSACryptoServiceProvider(cspp);
            byte[] keyEncrypted = rsa.Encrypt(aes.Key, false);

            // Create byte arrays to contain
            // the length values of the key and IV.
            byte[] LenK = new byte[4];
            byte[] LenIV = new byte[4];

            int lKey = keyEncrypted.Length;
            LenK = BitConverter.GetBytes(lKey);
            int lIV = aes.IV.Length;
            LenIV = BitConverter.GetBytes(lIV);

            // Write the following to the FileStream
            // for the encrypted file (outFs):
            // - length of the key
            // - length of the IV
            // - ecrypted key
            // - the IV
            // - the encrypted cipher content

            int startFileName = inFile.LastIndexOf("\\") + 1;
            // Change the file's extension to ".enc"
            string outFile = EncrFolder + inFile.Substring(startFileName, inFile.LastIndexOf(".") - startFileName) + ".enc";

            using (FileStream outFs = new FileStream(outFile, FileMode.Create))
            {

                outFs.Write(LenK, 0, 4);
                outFs.Write(LenIV, 0, 4);
                outFs.Write(keyEncrypted, 0, lKey);
                outFs.Write(aes.IV, 0, lIV);

                // Now write the cipher text using
                // a CryptoStream for encrypting.
                using (CryptoStream outStreamEncrypted = new CryptoStream(outFs, transform, CryptoStreamMode.Write))
                {

                    // By encrypting a chunk at
                    // a time, you can save memory
                    // and accommodate large files.
                    int count = 0;
                    int offset = 0;

                    // blockSizeBytes can be any arbitrary size.
                    int blockSizeBytes = aes.BlockSize / 8;
                    byte[] data = new byte[blockSizeBytes];
                    int bytesRead = 0;

                    using (FileStream inFs = new FileStream(inFile, FileMode.Open))
                    {
                        do
                        {
                            count = inFs.Read(data, 0, blockSizeBytes);
                            offset += count;
                            outStreamEncrypted.Write(data, 0, count);
                            bytesRead += blockSizeBytes;
                        }
                        while (count > 0);
                        inFs.Close();
                    }
                    outStreamEncrypted.FlushFinalBlock();
                    outStreamEncrypted.Close();
                }
                outFs.Close();
            }
        }

        //Decrittografia di un file
        //Per questa attività vengono usati due metodi: il metodo gestore eventi per il pulsante Decrypt File(buttonDecryptFile_Click) e il metodo DecryptFile.Il primo metodo visualizza una finestra di dialogo per la selezione di un file e passa il nome file al secondo metodo, che esegue la decrittografia.
        //Il metodo Decrypt esegue le operazioni seguenti:
        //Crea un Aes algoritmo simmetrico per decrittografare il contenuto.
        //Legge i primi otto byte del pacchetto crittografato FileStream in matrici di byte per ottenere le lunghezze della chiave e del vettore di inizializzazione crittografati.
        //Estrae la chiave e il vettore di inizializzazione dal pacchetto di crittografia in matrici di byte.
        //Crea un oggetto RSACryptoServiceProvider per decrittografare la chiave Aes.
        //Usa un oggetto CryptoStream per leggere e decrittografare la sezione del testo crittografato del pacchetto di crittografia FileStream, in blocchi di byte, nell'oggetto FileStream per il file decrittografato. Quando questa operazione è terminata, la decrittografia è completata.
        //Aggiungere il codice seguente come gestore eventi Click per il pulsante Decrypt File.
        private void buttonDecryptFile_Click(object sender, EventArgs e)
        {
            if (rsa == null)
            {
                MessageBox.Show("Key not set.");
            }
            else
            {
                // Display a dialog box to select the encrypted file.
                openFileDialog2.InitialDirectory = EncrFolder;
                if (openFileDialog2.ShowDialog() == DialogResult.OK)
                {
                    string fName = openFileDialog2.FileName;
                    if (fName != null)
                    {
                        FileInfo fi = new FileInfo(fName);
                        string name = fi.Name;
                        DecryptFile(name);
                    }
                }
            }
        }

        //Aggiungere il metodo DecryptFile seguente al form.
        private void DecryptFile(string inFile)
        {

            // Create instance of Aes for
            // symetric decryption of the data.
            Aes aes = Aes.Create();

            // Create byte arrays to get the length of
            // the encrypted key and IV.
            // These values were stored as 4 bytes each
            // at the beginning of the encrypted package.
            byte[] LenK = new byte[4];
            byte[] LenIV = new byte[4];

            // Construct the file name for the decrypted file.
            string outFile = DecrFolder + inFile.Substring(0, inFile.LastIndexOf(".")) + ".txt";

            // Use FileStream objects to read the encrypted
            // file (inFs) and save the decrypted file (outFs).
            using (FileStream inFs = new FileStream(EncrFolder + inFile, FileMode.Open))
            {

                inFs.Seek(0, SeekOrigin.Begin);
                inFs.Seek(0, SeekOrigin.Begin);
                inFs.Read(LenK, 0, 3);
                inFs.Seek(4, SeekOrigin.Begin);
                inFs.Read(LenIV, 0, 3);

                // Convert the lengths to integer values.
                int lenK = BitConverter.ToInt32(LenK, 0);
                int lenIV = BitConverter.ToInt32(LenIV, 0);

                // Determine the start postition of
                // the ciphter text (startC)
                // and its length(lenC).
                int startC = lenK + lenIV + 8;
                int lenC = (int)inFs.Length - startC;

                // Create the byte arrays for
                // the encrypted Aes key,
                // the IV, and the cipher text.
                byte[] KeyEncrypted = new byte[lenK];
                byte[] IV = new byte[lenIV];

                // Extract the key and IV
                // starting from index 8
                // after the length values.
                inFs.Seek(8, SeekOrigin.Begin);
                inFs.Read(KeyEncrypted, 0, lenK);
                inFs.Seek(8 + lenK, SeekOrigin.Begin);
                inFs.Read(IV, 0, lenIV);
                Directory.CreateDirectory(DecrFolder);
                // Use RSACryptoServiceProvider
                // to decrypt the AES key.
                byte[] KeyDecrypted = rsa.Decrypt(KeyEncrypted, false);

                // Decrypt the key.
                ICryptoTransform transform = aes.CreateDecryptor(KeyDecrypted, IV);

                // Decrypt the cipher text from
                // from the FileSteam of the encrypted
                // file (inFs) into the FileStream
                // for the decrypted file (outFs).
                using (FileStream outFs = new FileStream(outFile, FileMode.Create))
                {

                    int count = 0;
                    int offset = 0;

                    // blockSizeBytes can be any arbitrary size.
                    int blockSizeBytes = aes.BlockSize / 8;
                    byte[] data = new byte[blockSizeBytes];

                    // By decrypting a chunk a time,
                    // you can save memory and
                    // accommodate large files.

                    // Start at the beginning
                    // of the cipher text.
                    inFs.Seek(startC, SeekOrigin.Begin);
                    using (CryptoStream outStreamDecrypted = new CryptoStream(outFs, transform, CryptoStreamMode.Write))
                    {
                        do
                        {
                            count = inFs.Read(data, 0, blockSizeBytes);
                            offset += count;
                            outStreamDecrypted.Write(data, 0, count);
                        }
                        while (count > 0);

                        outStreamDecrypted.FlushFinalBlock();
                        outStreamDecrypted.Close();
                    }
                    outFs.Close();
                }
                inFs.Close();
            }
        }

        //Esportazione di una chiave pubblica
        //Questa attività salva la chiave creata dal pulsante Create Keys in un file.Esporta solo i parametri pubblici.
        //Questa attività simula lo scenario in cui Alice fornisce a Bob la sua chiave pubblica affinché egli possa crittografare i file per Alice.Bob e altri utenti che dispongono di quella chiave pubblica non saranno in grado di decrittografarli poiché non possiedono la coppia di chiavi completa con i parametri privati.
        //Aggiungere il codice seguente come gestore eventi Click per il pulsante Export Public Key (buttonExportPublicKey_Click).
        void buttonExportPublicKey()
        {
            // Save the public key created by the RSA
            // to a file. Caution, persisting the
            // key to a file is a security risk.
            Directory.CreateDirectory(EncrFolder);
            StreamWriter sw = new StreamWriter(PubKeyFile, false);
            sw.Write(rsa.ToXmlString(false));
            sw.Close();
        }

        //Importazione di una chiave pubblica
        //Questa attività carica la chiave con solo parametri pubblici, come creati dal pulsante Export Public Key e la imposta come nome del contenitore di chiavi.
        //Questa attività simula lo scenario di Bob che carica la chiave di Alice con solo parametri pubblici in modo che possa crittografare file per conto di Alice.
        //Aggiungere il codice seguente come gestore eventi Click per il pulsante Import Public Key(buttonImportPublicKey_Click).
        void buttonImportPublicKey()
        {
            StreamReader sr = new StreamReader(PubKeyFile);
            cspp.KeyContainerName = keyName;
            rsa = new RSACryptoServiceProvider(cspp);
            string keytxt = sr.ReadToEnd();
            rsa.FromXmlString(keytxt);
            rsa.PersistKeyInCsp = true;
            if (rsa.PublicOnly == true)
                label1.Text = "Key: " + cspp.KeyContainerName + " - Public Only";
            else
                label1.Text = "Key: " + cspp.KeyContainerName + " - Full Key Pair";
            sr.Close();
        }
        //Recupero di una chiave privata
        //Questa attività imposta il nome del contenitore di chiavi sul nome della chiave creata mediante il pulsante Create Keys.Il contenitore di chiavi conterrà la coppia di chiavi completa con parametri privati.
        //Questa attività simula lo scenario di Alice che usa la propria chiave privata per decrittografare file crittografati da Bob.
        //Aggiungere il codice seguente come gestore eventi Click per il pulsante Get Private Key (buttonGetPrivateKey_Click).

        private void buttonGetPrivateKey()
        {
            cspp.KeyContainerName = keyName;

            rsa = new RSACryptoServiceProvider(cspp);
            rsa.PersistKeyInCsp = true;

            if (rsa.PublicOnly == true)
                label1.Text = "Key: " + cspp.KeyContainerName + " - Public Only";
            else
                label1.Text = "Key: " + cspp.KeyContainerName + " - Full Key Pair";
        }

    }


    public class StoreKey
    {
        public StoreKey()
        {
            try
            {
                // Create a key and save it in a container.
                GenKey_SaveInContainer("MyKeyContainer");

                // Retrieve the key from the container.
                GetKeyFromContainer("MyKeyContainer");

                // Delete the key from the container.
                DeleteKeyFromContainer("MyKeyContainer");

                // Create a key and save it in a container.
                GenKey_SaveInContainer("MyKeyContainer");

                // Delete the key from the container.
                DeleteKeyFromContainer("MyKeyContainer");
            }
            catch (CryptographicException e)
            {
                Console.WriteLine(e.Message);
            }
        }

        private static void GenKey_SaveInContainer(string containerName)
        {
            // Create the CspParameters object and set the key container
            // name used to store the RSA key pair.
            var parameters = new CspParameters
            {
                KeyContainerName = containerName
            };

            // Create a new instance of RSACryptoServiceProvider that accesses
            // the key container MyKeyContainerName.
            var rsa = new RSACryptoServiceProvider(parameters);

            // Display the key information to the console.
            Console.WriteLine($"Key added to container: \n  {rsa.ToXmlString(true)}");
        }

        private static void GetKeyFromContainer(string containerName)
        {
            // Create the CspParameters object and set the key container
            // name used to store the RSA key pair.
            var parameters = new CspParameters
            {
                KeyContainerName = containerName
            };

            // Create a new instance of RSACryptoServiceProvider that accesses
            // the key container MyKeyContainerName.
            var rsa = new RSACryptoServiceProvider(parameters);

            // Display the key information to the console.
            Console.WriteLine($"Key retrieved from container : \n {rsa.ToXmlString(true)}");
        }

        private static void DeleteKeyFromContainer(string containerName)
        {
            // Create the CspParameters object and set the key container
            // name used to store the RSA key pair.
            var parameters = new CspParameters
            {
                KeyContainerName = containerName
            };

            // Create a new instance of RSACryptoServiceProvider that accesses
            // the key container.
            var rsa = new RSACryptoServiceProvider(parameters)
            {
                // Delete the key entry in the container.
                PersistKeyInCsp = false
            };

            // Call Clear to release resources and delete the key from the container.
            rsa.Clear();

            Console.WriteLine("Key deleted.");
        }
    }

    public class SimmetricKey
    {
        SimmetricKey()
        {
            Aes aes = Aes.Create();
            aes.GenerateIV();
            aes.GenerateKey();
        }
    }
    public class SimmetricCrypt
    {
        public SimmetricCrypt()
        {
            try
            {
                //Create a file stream
                FileStream myStream = new FileStream("TestData.txt", FileMode.OpenOrCreate);

                //Create a new instance of the default Aes implementation class  
                // and encrypt the stream.  
                Aes aes = Aes.Create();

                byte[] key = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16 };
                byte[] iv = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16 };

                //Create a CryptoStream, pass it the FileStream, and encrypt
                //it with the Aes class.  
                CryptoStream cryptStream = new CryptoStream(
                    myStream,
                    aes.CreateEncryptor(key, iv),
                    CryptoStreamMode.Write);

                //Create a StreamWriter for easy writing to the
                //file stream.  
                StreamWriter sWriter = new StreamWriter(cryptStream);

                //Write to the stream.  
                sWriter.WriteLine("Hello World!");

                //Close all the connections.  
                sWriter.Close();
                cryptStream.Close();
                myStream.Close();

                //Inform the user that the message was written  
                //to the stream.  
                Console.WriteLine("The file was encrypted.");
            }
            catch
            {
                //Inform the user that an exception was raised.  
                Console.WriteLine("The encryption failed.");
                throw;
            }
        }

    }
    public class SimmetricDecrypt
    {
        static SimmetricDecrypt()
        {
            //The key and IV must be the same values that were used
            //to encrypt the stream.
            byte[] key = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16 };
            byte[] iv = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16 };
            try
            {
                //Create a file stream.
                FileStream myStream = new FileStream("TestData.txt", FileMode.Open);

                //Create a new instance of the default Aes implementation class
                Aes aes = Aes.Create();

                //Create a CryptoStream, pass it the file stream, and decrypt
                //it with the Aes class using the key and IV.
                CryptoStream cryptStream = new CryptoStream(
                   myStream,
                   aes.CreateDecryptor(key, iv),
                   CryptoStreamMode.Read);

                //Read the stream.
                StreamReader sReader = new StreamReader(cryptStream);

                //Display the message.
                Console.WriteLine("The decrypted original message: {0}", sReader.ReadToEnd());

                //Close the streams.
                sReader.Close();
                myStream.Close();
            }
            //Catch any exceptions.
            catch
            {
                Console.WriteLine("The decryption failed.");
                throw;
            }
        }
    }


    public class SimmetricCryptXML
    {
        SimmetricCryptXML()
        {
            //Generare una chiave simmetrica usando la classe Aes. 
            //Questa chiave verrà usata per crittografare l'elemento XML.
            Aes key = null;
            try
            {
                // Create a new AES key.
                key = Aes.Create();

                //Creare un oggetto XmlDocument caricando un file XML dal disco. L'oggetto XmlDocument contiene l'elemento XML da crittografare.
                // Load an XML document.
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.PreserveWhitespace = true;
                xmlDoc.Load("test.xml");

                string ElementName = null;
                //Individuare l'elemento specificato nell'oggetto XmlDocument e creare un nuovo oggetto XmlElement per rappresentare l'elemento che si vuole crittografare: "creditcard" è crittografato.
                XmlElement elementToEncrypt = xmlDoc.GetElementsByTagName(ElementName)[0] as XmlElement;

                //Creare una nuova istanza della classe EncryptedXml e usarla per crittografare l'oggetto XmlElement con la chiave simmetrica. Il metodo EncryptData restituisce l'elemento crittografato come una matrice di byte crittografati.
                EncryptedXml eXml = new EncryptedXml();
                byte[] encryptedElement = eXml.EncryptData(elementToEncrypt, key, false);

                //Costruire un oggetto EncryptedData e popolarlo con l'identificatore dell'URL dell'elemento di crittografia XML. Questo identificatore dell'URL comunica a chi esegue la decrittografia che l'elemento XML contiene un elemento crittografato. È possibile usare il campo XmlEncElementUrl per specificare l'identificatore dell'URL.
                EncryptedData edElement = new EncryptedData();
                edElement.Type = EncryptedXml.XmlEncElementUrl;

                //Creare un oggetto EncryptionMethod inizializzato sull'identificatore dell'URL dell'algoritmo di crittografia usato per generare la chiave. Passare l'oggetto EncryptionMethod alla proprietà EncryptionMethod.

                string encryptionMethod = null;

                if (key is Aes)
                {
                    encryptionMethod = EncryptedXml.XmlEncAES256Url;
                }
                else
                {
                    // Throw an exception if the transform is not AES
                    throw new CryptographicException("The specified algorithm is not supported or not recommended for XML Encryption.");
                }

                edElement.EncryptionMethod = new EncryptionMethod(encryptionMethod);

                //Aggiungere i dati dell'elemento crittografato all'oggetto EncryptedData.

                edElement.CipherData.CipherValue = encryptedElement;

                //Sostituire l'elemento dall'oggetto XmlDocument originale con l'elemento EncryptedData.
                EncryptedXml.ReplaceElement(elementToEncrypt, edElement, false);
                /*
                 <root>  
    <creditcard>  
        <number>19834209</number>  
        <expiry>02/02/2002</expiry>  
    </creditcard>  
</root>  */
            }
            catch (Exception e)
            { }
        }
        static void Run()
        {
            Aes key = null;

            try
            {
                // Create a new AES key.
                key = Aes.Create();
                // Load an XML document.
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.PreserveWhitespace = true;
                xmlDoc.Load("test.xml");

                // Encrypt the "creditcard" element.
                Encrypt(xmlDoc, "creditcard", key);

                Console.WriteLine("The element was encrypted");

                Console.WriteLine(xmlDoc.InnerXml);

                Decrypt(xmlDoc, key);

                Console.WriteLine("The element was decrypted");

                Console.WriteLine(xmlDoc.InnerXml);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                // Clear the key.
                if (key != null)
                {
                    key.Clear();
                }
            }
        }

        public static void Encrypt(XmlDocument Doc, string ElementName, SymmetricAlgorithm Key)
        {
            // Check the arguments.
            if (Doc == null)
                throw new ArgumentNullException("Doc");
            if (ElementName == null)
                throw new ArgumentNullException("ElementToEncrypt");
            if (Key == null)
                throw new ArgumentNullException("Alg");

            ////////////////////////////////////////////////
            // Find the specified element in the XmlDocument
            // object and create a new XmlElement object.
            ////////////////////////////////////////////////
            XmlElement elementToEncrypt = Doc.GetElementsByTagName(ElementName)[0] as XmlElement;
            // Throw an XmlException if the element was not found.
            if (elementToEncrypt == null)
            {
                throw new XmlException("The specified element was not found");
            }

            //////////////////////////////////////////////////
            // Create a new instance of the EncryptedXml class
            // and use it to encrypt the XmlElement with the
            // symmetric key.
            //////////////////////////////////////////////////

            EncryptedXml eXml = new EncryptedXml();

            byte[] encryptedElement = eXml.EncryptData(elementToEncrypt, Key, false);
            ////////////////////////////////////////////////
            // Construct an EncryptedData object and populate
            // it with the desired encryption information.
            ////////////////////////////////////////////////

            EncryptedData edElement = new EncryptedData();
            edElement.Type = EncryptedXml.XmlEncElementUrl;

            // Create an EncryptionMethod element so that the
            // receiver knows which algorithm to use for decryption.
            // Determine what kind of algorithm is being used and
            // supply the appropriate URL to the EncryptionMethod element.

            string encryptionMethod = null;

            if (Key is Aes)
            {
                encryptionMethod = EncryptedXml.XmlEncAES256Url;
            }
            else
            {
                // Throw an exception if the transform is not AES
                throw new CryptographicException("The specified algorithm is not supported or not recommended for XML Encryption.");
            }

            edElement.EncryptionMethod = new EncryptionMethod(encryptionMethod);

            // Add the encrypted element data to the
            // EncryptedData object.
            edElement.CipherData.CipherValue = encryptedElement;

            ////////////////////////////////////////////////////
            // Replace the element from the original XmlDocument
            // object with the EncryptedData element.
            ////////////////////////////////////////////////////
            EncryptedXml.ReplaceElement(elementToEncrypt, edElement, false);
        }

        public static void Decrypt(XmlDocument Doc, SymmetricAlgorithm Alg)
        {
            // Check the arguments.
            if (Doc == null)
                throw new ArgumentNullException("Doc");
            if (Alg == null)
                throw new ArgumentNullException("Alg");

            // Find the EncryptedData element in the XmlDocument.
            XmlElement encryptedElement = Doc.GetElementsByTagName("EncryptedData")[0] as XmlElement;

            // If the EncryptedData element was not found, throw an exception.
            if (encryptedElement == null)
            {
                throw new XmlException("The EncryptedData element was not found.");
            }

            // Create an EncryptedData object and populate it.
            EncryptedData edElement = new EncryptedData();
            edElement.LoadXml(encryptedElement);

            // Create a new EncryptedXml object.
            EncryptedXml exml = new EncryptedXml();

            // Decrypt the element using the symmetric key.
            byte[] rgbOutput = exml.DecryptData(edElement, Alg);

            // Replace the encryptedData element with the plaintext XML element.
            exml.ReplaceData(encryptedElement, rgbOutput);
        }
 
    }

    public class SimmetricDecryptXML
    {
        XmlElement Doc { get; set; }
        public object Alg { get; private set; }

        void run()
        {
            //Crittografare un elemento XML con la chiave generata in precedenza usando le tecniche descritte in procedura: crittografare gli elementi XML con chiavi simmetriche.

            //Trovare l' EncryptedData elemento <> (definito dallo standard di crittografia XML) in un XmlDocument oggetto che contiene il codice XML crittografato e creare un nuovo XmlElement oggetto per rappresentare tale elemento.
            XmlElement encryptedElement = Doc.GetElementsByTagName("EncryptedData")[0] as XmlElement;
            
            //Creare un oggetto EncryptedData caricando i dati XML non elaborati dall'oggetto XmlElement creato in precedenza.
            EncryptedData edElement = new EncryptedData();
            edElement.LoadXml(encryptedElement);
 
            //Creare un nuovo oggetto EncryptedXml e usarlo per decrittografare i dati XML mediante la stessa chiave usata per la crittografia.
            EncryptedXml exml = new EncryptedXml();

            // Decrypt the element using the symmetric key.
            byte[] rgbOutput = exml.DecryptData(edElement, Alg);
            //Sostituire l'elemento crittografato con l'elemento di testo normale appena decrittografato all'interno del documento XML.
            exml.ReplaceData(encryptedElement, rgbOutput);
        }
        static SimmetricDecryptXML()
        {
            Aes Key = null;

            try
            {
                // Create a new AES key.
                Key = Aes.Create();
                // Load an XML document.
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.PreserveWhitespace = true;
                xmlDoc.Load("test.xml");

                // Encrypt the "creditcard" element.
                Encrypt(xmlDoc, "creditcard", Key);

                Console.WriteLine("The element was encrypted");

                Console.WriteLine(xmlDoc.InnerXml);

                Decrypt(xmlDoc, Key);

                Console.WriteLine("The element was decrypted");

                Console.WriteLine(xmlDoc.InnerXml);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                // Clear the key.
                if (Key != null)
                {
                    Key.Clear();
                }
            }
        }

        public static void Encrypt(XmlDocument Doc, string ElementName, SymmetricAlgorithm Key)
        {
            // Check the arguments.
            if (Doc == null)
                throw new ArgumentNullException("Doc");
            if (ElementName == null)
                throw new ArgumentNullException("ElementToEncrypt");
            if (Key == null)
                throw new ArgumentNullException("Alg");

            ////////////////////////////////////////////////
            // Find the specified element in the XmlDocument
            // object and create a new XmlElement object.
            ////////////////////////////////////////////////
            XmlElement elementToEncrypt = Doc.GetElementsByTagName(ElementName)[0] as XmlElement;
            // Throw an XmlException if the element was not found.
            if (elementToEncrypt == null)
            {
                throw new XmlException("The specified element was not found");
            }

            //////////////////////////////////////////////////
            // Create a new instance of the EncryptedXml class
            // and use it to encrypt the XmlElement with the
            // symmetric key.
            //////////////////////////////////////////////////

            EncryptedXml eXml = new EncryptedXml();

            byte[] encryptedElement = eXml.EncryptData(elementToEncrypt, Key, false);
            ////////////////////////////////////////////////
            // Construct an EncryptedData object and populate
            // it with the desired encryption information.
            ////////////////////////////////////////////////

            EncryptedData edElement = new EncryptedData();
            edElement.Type = EncryptedXml.XmlEncElementUrl;

            // Create an EncryptionMethod element so that the
            // receiver knows which algorithm to use for decryption.
            // Determine what kind of algorithm is being used and
            // supply the appropriate URL to the EncryptionMethod element.

            string encryptionMethod = null;

            if (Key is Aes)
            {
                encryptionMethod = EncryptedXml.XmlEncAES256Url;
            }
            else
            {
                // Throw an exception if the transform is not AES
                throw new CryptographicException("The specified algorithm is not supported or not recommended for XML Encryption.");
            }

            edElement.EncryptionMethod = new EncryptionMethod(encryptionMethod);

            // Add the encrypted element data to the
            // EncryptedData object.
            edElement.CipherData.CipherValue = encryptedElement;

            ////////////////////////////////////////////////////
            // Replace the element from the original XmlDocument
            // object with the EncryptedData element.
            ////////////////////////////////////////////////////
            EncryptedXml.ReplaceElement(elementToEncrypt, edElement, false);
        }

        public static void Decrypt(XmlDocument Doc, SymmetricAlgorithm Alg)
        {
            // Check the arguments.
            if (Doc == null)
                throw new ArgumentNullException("Doc");
            if (Alg == null)
                throw new ArgumentNullException("Alg");

            // Find the EncryptedData element in the XmlDocument.
            XmlElement encryptedElement = Doc.GetElementsByTagName("EncryptedData")[0] as XmlElement;

            // If the EncryptedData element was not found, throw an exception.
            if (encryptedElement == null)
            {
                throw new XmlException("The EncryptedData element was not found.");
            }

            // Create an EncryptedData object and populate it.
            EncryptedData edElement = new EncryptedData();
            edElement.LoadXml(encryptedElement);

            // Create a new EncryptedXml object.
            EncryptedXml exml = new EncryptedXml();

            // Decrypt the element using the symmetric key.
            byte[] rgbOutput = exml.DecryptData(edElement, Alg);

            // Replace the encryptedData element with the plaintext XML element.
            exml.ReplaceData(encryptedElement, rgbOutput);
        }

//        <root>  
//    <creditcard>  
//        <number>19834209</number>  
//        <expiry>02/02/2002</expiry>  
//    </creditcard>  
//</root> 
    }

    public class AsimmetricKey
    {
        AsimmetricKey()
        {
            //Generate a public/private key pair.  
            RSA rsa = RSA.Create();
            //Save the public key information to an RSAParameters structure.  
            RSAParameters rsaKeyInfo = rsa.ExportParameters(false);


        }
    }
    class AsimmetricCrypt
    {
        static AsimmetricCrypt()
        {
            //Initialize the byte arrays to the public key information.  
            byte[] modulus = {214,46,220,83,160,73,40,39,201,155,19,202,3,11,191,178,56,
            74,90,36,248,103,18,144,170,163,145,87,54,61,34,220,222,
            207,137,149,173,14,92,120,206,222,158,28,40,24,30,16,175,
            108,128,35,230,118,40,121,113,125,216,130,11,24,90,48,194,
            240,105,44,76,34,57,249,228,125,80,38,9,136,29,117,207,139,
            168,181,85,137,126,10,126,242,120,247,121,8,100,12,201,171,
            38,226,193,180,190,117,177,87,143,242,213,11,44,180,113,93,
            106,99,179,68,175,211,164,116,64,148,226,254,172,147};

            byte[] exponent = { 1, 0, 1 };

            //Create values to store encrypted symmetric keys.  
            byte[] encryptedSymmetricKey;
            byte[] encryptedSymmetricIV;

            //Create a new instance of the RSA class.  
            RSA rsa = RSA.Create();

            //Create a new instance of the RSAParameters structure.  
            RSAParameters rsaKeyInfo = new RSAParameters();

            //Set rsaKeyInfo to the public key values.
            rsaKeyInfo.Modulus = modulus;
            rsaKeyInfo.Exponent = exponent;

            //Import key parameters into rsa.  
            rsa.ImportParameters(rsaKeyInfo);

            //Create a new instance of the default Aes implementation class.  
            Aes aes = Aes.Create();

            //Encrypt the symmetric key and IV.  
            encryptedSymmetricKey = rsa.Encrypt(aes.Key, RSAEncryptionPadding.Pkcs1);
            encryptedSymmetricIV = rsa.Encrypt(aes.IV, RSAEncryptionPadding.Pkcs1);
        }
    }

    class AsimmetricDecrypt
    {
        AsimmetricDecrypt()
        {
            //Create a new instance of the RSA class.
            RSA rsa = RSA.Create();

            // Export the public key information and send it to a third party.
            // Wait for the third party to encrypt some data and send it back.

            //Decrypt the symmetric key and IV.
            symmetricKey = rsa.Decrypt(encryptedSymmetricKey, RSAEncryptionPadding.Pkcs1);
            symmetricIV = rsa.Decrypt(encryptedSymmetricIV, RSAEncryptionPadding.Pkcs1);
        }
    }
    class AsimmetricCryptXML
    {
        AsimmetricCrytpXML()
        {
            //Creare un oggetto CspParameters e specificare il nome del contenitore di chiavi.
            CspParameters cspParams = new CspParameters();
            cspParams.KeyContainerName = "XML_ENC_RSA_KEY";
            
            //Generare una chiave simmetrica usando la classe RSACryptoServiceProvider. La chiave viene salvata automaticamente nel contenitore di chiavi quando si passa l'oggetto CspParameters al costruttore della classe RSACryptoServiceProvider. Questa chiave verrà usata per crittografare la chiave di sessione AES e può essere recuperata in un secondo momento per decrittografarla.
            RSACryptoServiceProvider rsaKey = new RSACryptoServiceProvider(cspParams);
            
            //Creare un oggetto XmlDocument caricando un file XML dal disco. L'oggetto XmlDocument contiene l'elemento XML da crittografare.

            // Create an XmlDocument object.
            XmlDocument xmlDoc = new XmlDocument();

            // Load an XML file into the XmlDocument object.
            try
            {
                xmlDoc.PreserveWhitespace = true;
                xmlDoc.Load("test.xml");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            //Individuare l'elemento specificato nell'oggetto XmlDocument e creare un nuovo oggetto XmlElement per rappresentare l'elemento che si vuole crittografare. In questo esempio l'elemento "creditcard" è crittografato.
            XmlElement elementToEncrypt = xmlDoc.GetElementsByTagName(ElementToEncrypt)[0] as XmlElement;

            // Throw an XmlException if the element was not found.
            if (elementToEncrypt == null)
            {
                throw new XmlException("The specified element was not found");
            }
            //Creare una nuova chiave di sessione usando la classe Aes. Questa chiave crittograferà l'elemento XML e quindi verrà crittografata a sua volta e inserita nel documento XML.
            // Create an AES key.
            sessionKey = Aes.Create();
            //Creare una nuova istanza della classe EncryptedXml e usarla per crittografare l'elemento specificato mediante la chiave di sessione. Il metodo EncryptData restituisce l'elemento crittografato come una matrice di byte crittografati.
            EncryptedXml eXml = new EncryptedXml();

            byte[] encryptedElement = eXml.EncryptData(elementToEncrypt, sessionKey, false);
            //Costruire un oggetto EncryptedData e popolarlo con l'identificatore dell'URL dell'elemento XML crittografato. Questo identificatore dell'URL comunica a chi esegue la decrittografia che l'elemento XML contiene un elemento crittografato. È possibile usare il campo XmlEncElementUrl per specificare l'identificatore dell'URL. L'elemento XML di testo non crittografato verrà sostituito da un<EncryptedData elemento> incapsulato da questo EncryptedData oggetto.
            EncryptedData edElement = new EncryptedData();
            edElement.Type = EncryptedXml.XmlEncElementUrl;
            edElement.Id = EncryptionElementID;
            
            //Creare un oggetto EncryptionMethod inizializzato sull'identificatore dell'URL dell'algoritmo di crittografia usato per generare la chiave di sessione. Passare l'oggetto EncryptionMethod alla proprietà EncryptionMethod.
            edElement.EncryptionMethod = new EncryptionMethod(EncryptedXml.XmlEncAES256Url);
            
            //Creare un oggetto EncryptedKey in cui includere la chiave di sessione crittografata.Crittografare la chiave di sessione, aggiungerla all'oggetto EncryptedKey e immettere un nome di chiave di sessione e l'URL dell'identificatore della chiave.
            EncryptedKey ek = new EncryptedKey();
            byte[] encryptedKey = EncryptedXml.EncryptKey(sessionKey.Key, Alg, false);
            ek.CipherData = new CipherData(encryptedKey);
            ek.EncryptionMethod = new EncryptionMethod(EncryptedXml.XmlEncRSA15Url);
            
            //Creare un nuovo oggetto DataReference che esegue il mapping dei dati crittografati a una chiave di sessione specifica. Questo passaggio facoltativo permette di specificare con facilità che più parti di un documento XML sono state crittografate da una singola chiave.
            DataReference dRef = new DataReference();

            // Specify the EncryptedData URI.
            dRef.Uri = "#" + EncryptionElementID;

            // Add the DataReference to the EncryptedKey.
            ek.AddReference(dRef);
            //Aggiungere la chiave crittografata all'oggetto EncryptedData.
            edElement.KeyInfo.AddClause(new KeyInfoEncryptedKey(ek));
            
            //Creare un nuovo oggetto KeyInfo per specificare il nome della chiave RSA. Aggiungerlo all'oggetto EncryptedData. Ciò permette a chi esegue la crittografia di identificare la chiave asimmetrica corretta da usare per decrittografare la chiave di sessione.
            
            // Create a new KeyInfoName element.
            KeyInfoName kin = new KeyInfoName();

            // Specify a name for the key.
            kin.Value = KeyName;

            // Add the KeyInfoName element to the
            // EncryptedKey object.
            ek.KeyInfo.AddClause(kin);

            //Aggiungere i dati dell'elemento crittografato all'oggetto EncryptedData.
            edElement.CipherData.CipherValue = encryptedElement;
            
            //Sostituire l'elemento dall'oggetto XmlDocument originale con l'elemento EncryptedData.
            EncryptedXml.ReplaceElement(elementToEncrypt, edElement, false);
            
            //Salvare l'oggetto XmlDocument.
            xmlDoc.Save("test.xml");
    
//<root>
//    < creditcard >
//        < number > 19834209 </ number >
//        < expiry > 02 / 02 / 2002 </ expiry >
//    </ creditcard >
//</ root >  
}
        static void Run()
        {
            // Create an XmlDocument object.
            XmlDocument xmlDoc = new XmlDocument();

            // Load an XML file into the XmlDocument object.
            try
            {
                xmlDoc.PreserveWhitespace = true;
                xmlDoc.Load("test.xml");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            // Create a new CspParameters object to specify
            // a key container.
            CspParameters cspParams = new CspParameters();
            cspParams.KeyContainerName = "XML_ENC_RSA_KEY";

            // Create a new RSA key and save it in the container.  This key will encrypt
            // a symmetric key, which will then be encrypted in the XML document.
            RSACryptoServiceProvider rsaKey = new RSACryptoServiceProvider(cspParams);

            try
            {
                // Encrypt the "creditcard" element.
                Encrypt(xmlDoc, "creditcard", "EncryptedElement1", rsaKey, "rsaKey");

                // Save the XML document.
                xmlDoc.Save("test.xml");

                // Display the encrypted XML to the console.
                Console.WriteLine("Encrypted XML:");
                Console.WriteLine();
                Console.WriteLine(xmlDoc.OuterXml);
                Decrypt(xmlDoc, rsaKey, "rsaKey");
                xmlDoc.Save("test.xml");
                // Display the encrypted XML to the console.
                Console.WriteLine();
                Console.WriteLine("Decrypted XML:");
                Console.WriteLine();
                Console.WriteLine(xmlDoc.OuterXml);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                // Clear the RSA key.
                rsaKey.Clear();
            }

            Console.ReadLine();
        }

        public static void Encrypt(XmlDocument Doc, string ElementToEncrypt, string EncryptionElementID, RSA Alg, string KeyName)
        {
            // Check the arguments.
            if (Doc == null)
                throw new ArgumentNullException("Doc");
            if (ElementToEncrypt == null)
                throw new ArgumentNullException("ElementToEncrypt");
            if (EncryptionElementID == null)
                throw new ArgumentNullException("EncryptionElementID");
            if (Alg == null)
                throw new ArgumentNullException("Alg");
            if (KeyName == null)
                throw new ArgumentNullException("KeyName");

            ////////////////////////////////////////////////
            // Find the specified element in the XmlDocument
            // object and create a new XmlElement object.
            ////////////////////////////////////////////////
            XmlElement elementToEncrypt = Doc.GetElementsByTagName(ElementToEncrypt)[0] as XmlElement;

            // Throw an XmlException if the element was not found.
            if (elementToEncrypt == null)
            {
                throw new XmlException("The specified element was not found");
            }
            Aes sessionKey = null;

            try
            {
                //////////////////////////////////////////////////
                // Create a new instance of the EncryptedXml class
                // and use it to encrypt the XmlElement with the
                // a new random symmetric key.
                //////////////////////////////////////////////////

                // Create an AES key.
                sessionKey = Aes.Create();

                EncryptedXml eXml = new EncryptedXml();

                byte[] encryptedElement = eXml.EncryptData(elementToEncrypt, sessionKey, false);
                ////////////////////////////////////////////////
                // Construct an EncryptedData object and populate
                // it with the desired encryption information.
                ////////////////////////////////////////////////

                EncryptedData edElement = new EncryptedData();
                edElement.Type = EncryptedXml.XmlEncElementUrl;
                edElement.Id = EncryptionElementID;
                // Create an EncryptionMethod element so that the
                // receiver knows which algorithm to use for decryption.

                edElement.EncryptionMethod = new EncryptionMethod(EncryptedXml.XmlEncAES256Url);
                // Encrypt the session key and add it to an EncryptedKey element.
                EncryptedKey ek = new EncryptedKey();

                byte[] encryptedKey = EncryptedXml.EncryptKey(sessionKey.Key, Alg, false);

                ek.CipherData = new CipherData(encryptedKey);

                ek.EncryptionMethod = new EncryptionMethod(EncryptedXml.XmlEncRSA15Url);

                // Create a new DataReference element
                // for the KeyInfo element.  This optional
                // element specifies which EncryptedData
                // uses this key.  An XML document can have
                // multiple EncryptedData elements that use
                // different keys.
                DataReference dRef = new DataReference();

                // Specify the EncryptedData URI.
                dRef.Uri = "#" + EncryptionElementID;

                // Add the DataReference to the EncryptedKey.
                ek.AddReference(dRef);
                // Add the encrypted key to the
                // EncryptedData object.

                edElement.KeyInfo.AddClause(new KeyInfoEncryptedKey(ek));
                // Set the KeyInfo element to specify the
                // name of the RSA key.


                // Create a new KeyInfoName element.
                KeyInfoName kin = new KeyInfoName();

                // Specify a name for the key.
                kin.Value = KeyName;

                // Add the KeyInfoName element to the
                // EncryptedKey object.
                ek.KeyInfo.AddClause(kin);
                // Add the encrypted element data to the
                // EncryptedData object.
                edElement.CipherData.CipherValue = encryptedElement;
                ////////////////////////////////////////////////////
                // Replace the element from the original XmlDocument
                // object with the EncryptedData element.
                ////////////////////////////////////////////////////
                EncryptedXml.ReplaceElement(elementToEncrypt, edElement, false);
            }
            catch (Exception e)
            {
                // re-throw the exception.
                throw e;
            }
            finally
            {
                if (sessionKey != null)
                {
                    sessionKey.Clear();
                }
            }
        }

        public static void Decrypt(XmlDocument Doc, RSA Alg, string KeyName)
        {
            // Check the arguments.
            if (Doc == null)
                throw new ArgumentNullException("Doc");
            if (Alg == null)
                throw new ArgumentNullException("Alg");
            if (KeyName == null)
                throw new ArgumentNullException("KeyName");

            // Create a new EncryptedXml object.
            EncryptedXml exml = new EncryptedXml(Doc);

            // Add a key-name mapping.
            // This method can only decrypt documents
            // that present the specified key name.
            exml.AddKeyNameMapping(KeyName, Alg);

            // Decrypt the element.
            exml.DecryptDocument();
        }
    }
    class AsimmetricDecryptXML
    {
        public object KeyName { get; }
        public object Alg { get; }
        XmlDocument xmlDoc;
        AsimmetricDecryptXML(string Doc)
        {
            //Creare un oggetto CspParameters e specificare il nome del contenitore di chiavi.
            CspParameters cspParams = new CspParameters();
            cspParams.KeyContainerName = "XML_ENC_RSA_KEY";
           
            //Recuperare una chiave asimmetrica generata in precedenza dal contenitore usando l'oggetto RSACryptoServiceProvider. La chiave viene recuperata automaticamente dal contenitore di chiavi quando si passa l'oggetto CspParameters al costruttore RSACryptoServiceProvider.
            RSACryptoServiceProvider rsaKey = new RSACryptoServiceProvider(cspParams);
           
            //Creare un nuovo oggetto EncryptedXml per decrittografare il documento.
            // Create a new EncryptedXml object.
            EncryptedXml exml = new EncryptedXml(Doc);
            
            //Aggiungere un mapping di chiave / nome per associare la chiave RSA all'elemento entro il documento da decrittografare. È necessario usare per la chiave lo stesso nome specificato durante la crittografia del documento. Si noti che questo nome è distinto dal nome usato per identificare la chiave nel contenitore di chiavi specificato nel passaggio 1.
            exml.AddKeyNameMapping(KeyName, Alg);
           
            //Chiamare il DecryptDocument metodo per decrittografare l' EncryptedData elemento <>. Questo metodo usa la chiave RSA per decrittografare la chiave di sessione e usa automaticamente la chiave di sessione per decrittografare l'elemento XML. Sostituisce automaticamente anche l'elemento <EncryptedData> con il testo non crittografato originale.
            exml.DecryptDocument();
            
            //Salvare il documento XML.
            xmlDoc.Save("test.xml");
        }
        static void Run()
        {

            // Create an XmlDocument object.
            XmlDocument xmlDoc = new XmlDocument();

            // Load an XML file into the XmlDocument object.
            try
            {
                xmlDoc.PreserveWhitespace = true;
                xmlDoc.Load("test.xml");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            CspParameters cspParams = new CspParameters();
            cspParams.KeyContainerName = "XML_ENC_RSA_KEY";

            // Get the RSA key from the key container.  This key will decrypt
            // a symmetric key that was imbedded in the XML document.
            RSACryptoServiceProvider rsaKey = new RSACryptoServiceProvider(cspParams);

            try
            {

                // Decrypt the elements.
                Decrypt(xmlDoc, rsaKey, "rsaKey");

                // Save the XML document.
                xmlDoc.Save("test.xml");

                // Display the encrypted XML to the console.
                Console.WriteLine();
                Console.WriteLine("Decrypted XML:");
                Console.WriteLine();
                Console.WriteLine(xmlDoc.OuterXml);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                // Clear the RSA key.
                rsaKey.Clear();
            }

            Console.ReadLine();
        }

        public static void Decrypt(XmlDocument Doc, RSA Alg, string KeyName)
        {
            // Check the arguments.
            if (Doc == null)
                throw new ArgumentNullException("Doc");
            if (Alg == null)
                throw new ArgumentNullException("Alg");
            if (KeyName == null)
                throw new ArgumentNullException("KeyName");
            // Create a new EncryptedXml object.
            EncryptedXml exml = new EncryptedXml(Doc);

            // Add a key-name mapping.
            // This method can only decrypt documents
            // that present the specified key name.
            exml.AddKeyNameMapping(KeyName, Alg);

            // Decrypt the element.
            exml.DecryptDocument();
        }
    }

    class SignCrypt
    {
        void SignGeneration()
        {
            //The hash value to sign.
            byte[] hashValue = { 59, 4, 248, 102, 77, 97, 142, 201, 210, 12, 224, 93, 25, 41, 100, 197, 213, 134, 130, 135 };

            //The value to hold the signed value.
            byte[] signedHashValue;

            //Generate a public/private key pair.
            RSA rsa = RSA.Create();

            //Create an RSAPKCS1SignatureFormatter object and pass it the
            //RSA instance to transfer the private key.
            RSAPKCS1SignatureFormatter rsaFormatter = new RSAPKCS1SignatureFormatter(rsa);

            //Set the hash algorithm to SHA1.
            rsaFormatter.SetHashAlgorithm("SHA1");

            //Create a signature for hashValue and assign it to
            //signedHashValue.
            signedHashValue = rsaFormatter.CreateSignature(hashValue);
        }
        void SignCheckin()
        {
            RSAParameters rsaKeyInfo;
            rsaKeyInfo.Modulus = modulusData;
            rsaKeyInfo.Exponent = exponentData;


            RSA rsa = RSA.Create();
            rsa.ImportParameters(rsaKeyInfo);
            RSAPKCS1SignatureDeformatter rsaDeformatter = new RSAPKCS1SignatureDeformatter(rsa);
            rsaDeformatter.SetHashAlgorithm("SHA1");
            if (rsaDeformatter.VerifySignature(hashValue, signedHashValue))
            {
                Console.WriteLine("The signature is valid.");
            }
            else
            {
                Console.WriteLine("The signature is not valid.");
            }
        }
    }
    class SignXML
    {
        void Run() {
            //Creare un oggetto CspParameters e specificare il nome del contenitore di chiavi.
            CspParameters cspParams = new CspParameters();
            cspParams.KeyContainerName = "XML_DSIG_RSA_KEY";
            
            //Generare una chiave asimmetrica usando la classe RSACryptoServiceProvider. La chiave viene salvata automaticamente nel contenitore di chiavi quando si passa l'oggetto CspParameters al costruttore della classe RSACryptoServiceProvider. Questa chiave verrà usata per firmare il documento XML.
            RSACryptoServiceProvider rsaKey = new RSACryptoServiceProvider(cspParams);
            
            //Creare un oggetto XmlDocument caricando un file XML dal disco. L'oggetto XmlDocument contiene l'elemento XML da crittografare.
            XmlDocument xmlDoc = new XmlDocument();

            // Load an XML file into the XmlDocument object.
            xmlDoc.PreserveWhitespace = true;
            xmlDoc.Load("test.xml");
            
            //Creare un nuovo oggetto SignedXml e passare a esso l'oggetto XmlDocument.
            SignedXml signedXml = new SignedXml(xmlDoc);
            
            //Aggiungere la chiave di firma RSA all'oggetto SignedXml.
            signedXml.SigningKey = rsaKey;

            //Creare un oggetto Reference che descrive cosa firmare. Per firmare l'intero documento, impostare la proprietà Uri su "".

            // Create a reference to be signed.
            Reference reference = new Reference();
            reference.Uri = "";
            
            //Aggiungere un oggetto XmlDsigEnvelopedSignatureTransform all'oggetto Reference. Una trasformazione consente allo strumento di verifica di rappresentare i dati XML nello stesso modo usato da chi ha applicato la firma. I dati XML possono essere rappresentati in modi diversi, pertanto questo passaggio è fondamentale per la verifica.
            XmlDsigEnvelopedSignatureTransform env = new XmlDsigEnvelopedSignatureTransform();
            reference.AddTransform(env);
            
            //Aggiungere l'oggetto Reference all'oggetto SignedXml.
            signedXml.AddReference(reference);
            
            //Calcolare la firma chiamando il metodo ComputeSignature.
            signedXml.ComputeSignature();
            
            //Recuperare la rappresentazione XML della firma(un<Signature elemento>) e salvarla in un nuovo XmlElement oggetto.
            XmlElement xmlDigitalSignature = signedXml.GetXml();

            //Aggiungere l'elemento all'oggetto XmlDocument.
            xmlDoc.DocumentElement.AppendChild(xmlDoc.ImportNode(xmlDigitalSignature, true));
            
            //Salvare il documento.
            xmlDoc.Save("test.xml");

            //<root>
            //    < creditcard >
            //        < number > 19834209 </ number >
            //        < expiry > 02 / 02 / 2002 </ expiry >
            //    </ creditcard >
            //</ root > 
        }
        void Main(String[] args)
        {
            try
            {
                // Create a new CspParameters object to specify
                // a key container.
                CspParameters cspParams = new CspParameters();
                cspParams.KeyContainerName = "XML_DSIG_RSA_KEY";

                // Create a new RSA signing key and save it in the container.
                RSACryptoServiceProvider rsaKey = new RSACryptoServiceProvider(cspParams);

                // Create a new XML document.
                XmlDocument xmlDoc = new XmlDocument();

                // Load an XML file into the XmlDocument object.
                xmlDoc.PreserveWhitespace = true;
                xmlDoc.Load("test.xml");

                // Sign the XML document.
                SignXml(xmlDoc, rsaKey);

                Console.WriteLine("XML file signed.");

                // Save the document.
                xmlDoc.Save("test.xml");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        // Sign an XML file.
        // This document cannot be verified unless the verifying
        // code has the key with which it was signed.
        void SignXml(XmlDocument xmlDoc, RSA rsaKey)
            {
                // Check arguments.
                if (xmlDoc == null)
                    throw new ArgumentException(nameof(xmlDoc));
                if (rsaKey == null)
                    throw new ArgumentException(nameof(rsaKey));

                // Create a SignedXml object.
                SignedXml signedXml = new SignedXml(xmlDoc);

                // Add the key to the SignedXml document.
                signedXml.SigningKey = rsaKey;

                // Create a reference to be signed.
                Reference reference = new Reference();
                reference.Uri = "";

                // Add an enveloped transformation to the reference.
                XmlDsigEnvelopedSignatureTransform env = new XmlDsigEnvelopedSignatureTransform();
                reference.AddTransform(env);

                // Add the reference to the SignedXml object.
                signedXml.AddReference(reference);

                // Compute the signature.
                signedXml.ComputeSignature();

                // Get the XML representation of the signature and save
                // it to an XmlElement object.
                XmlElement xmlDigitalSignature = signedXml.GetXml();

                // Append the element to the XML document.
                xmlDoc.DocumentElement.AppendChild(xmlDoc.ImportNode(xmlDigitalSignature, true));
            }
       
    }
    public class VerifyXML
    {
        public Run()
        {
            //Per verificare il documento, è necessario usare la stessa chiave asimmetrica usata per la firma. Creare un oggetto CspParameters e specificare il nome del contenitore di chiavi usato per la firma.
            CspParameters cspParams = new CspParameters();
            cspParams.KeyContainerName = "XML_DSIG_RSA_KEY";
            
            //Recuperare la chiave pubblica usando la classe RSACryptoServiceProvider. La chiave viene caricata automaticamente dal contenitore di chiavi in base al nome quando si passa l'oggetto CspParameters al costruttore della classe RSACryptoServiceProvider.
            RSACryptoServiceProvider rsaKey = new RSACryptoServiceProvider(cspParams);
            
            //Creare un oggetto XmlDocument caricando un file XML dal disco. L'oggetto XmlDocument contiene il documento XML firmato da verificare.
            XmlDocument xmlDoc = new XmlDocument();

            // Load an XML file into the XmlDocument object.
            xmlDoc.PreserveWhitespace = true;
            xmlDoc.Load("test.xml");
            
            //Creare un nuovo oggetto SignedXml e passare a esso l'oggetto XmlDocument.
            SignedXml signedXml = new SignedXml(xmlDoc);
            
            //Trovare l' signature elemento <> e creare un nuovo XmlNodeList oggetto.
            XmlNodeList nodeList = xmlDoc.GetElementsByTagName("Signature");
            
            //Caricare il codice XML del primo<signature elemento> nell' SignedXml oggetto.
            signedXml.LoadXml((XmlElement)nodeList[0]);
            
            //Controllare la firma usando il metodo CheckSignature e la chiave pubblica RSA. Il metodo restituisce un valore booleano che indica l'esito positivo o negativo.
            return signedXml.CheckSignature(key);
        }
        public VerifyXML()
        {
            try
            {
                // Create a new CspParameters object to specify
                // a key container.
                CspParameters cspParams = new CspParameters();
                cspParams.KeyContainerName = "XML_DSIG_RSA_KEY";

                // Create a new RSA signing key and save it in the container.
                RSACryptoServiceProvider rsaKey = new RSACryptoServiceProvider(cspParams);

                // Create a new XML document.
                XmlDocument xmlDoc = new XmlDocument();

                // Load an XML file into the XmlDocument object.
                xmlDoc.PreserveWhitespace = true;
                xmlDoc.Load("test.xml");

                // Verify the signature of the signed XML.
                Console.WriteLine("Verifying signature...");
                bool result = VerifyXml(xmlDoc, rsaKey);

                // Display the results of the signature verification to
                // the console.
                if (result)
                {
                    Console.WriteLine("The XML signature is valid.");
                }
                else
                {
                    Console.WriteLine("The XML signature is not valid.");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        // Verify the signature of an XML file against an asymmetric
        // algorithm and return the result.
        public static Boolean VerifyXml(XmlDocument xmlDoc, RSA key)
        {
            // Check arguments.
            if (xmlDoc == null)
                throw new ArgumentException("xmlDoc");
            if (key == null)
                throw new ArgumentException("key");

            // Create a new SignedXml object and pass it
            // the XML document class.
            SignedXml signedXml = new SignedXml(xmlDoc);

            // Find the "Signature" node and create a new
            // XmlNodeList object.
            XmlNodeList nodeList = xmlDoc.GetElementsByTagName("Signature");

            // Throw an exception if no signature was found.
            if (nodeList.Count <= 0)
            {
                throw new CryptographicException("Verification failed: No Signature was found in the document.");
            }

            // This example only supports one signature for
            // the entire XML document.  Throw an exception
            // if more than one signature was found.
            if (nodeList.Count >= 2)
            {
                throw new CryptographicException("Verification failed: More that one signature was found for the document.");
            }

            // Load the first <signature> node.
            signedXml.LoadXml((XmlElement)nodeList[0]);

            // Check the signature and return the result.
            return signedXml.CheckSignature(key);
        }
    }
    class IntegrityDataHash
    {
        static IntegrityDataHash()
        {
            byte[] hashValue;

            string messageString = "This is the original message!";

            //Create a new instance of the UnicodeEncoding class to
            //convert the string into an array of Unicode bytes.
            UnicodeEncoding ue = new UnicodeEncoding();

            //Convert the string into an array of bytes.
            byte[] messageBytes = ue.GetBytes(messageString);

            //Create a new instance of the SHA256 class to create
            //the hash value.
            SHA256 shHash = SHA256.Create();

            //Create the hash value from the array of bytes.
            hashValue = shHash.ComputeHash(messageBytes);

            //Display the hash value to the console.
            foreach (byte b in hashValue)
            {
                Console.Write("{0} ", b);
            }
        }
        static void IntegrityDataHashChechin()
        {
            //This hash value is produced from "This is the original message!"
            //using SHA256.
            byte[] sentHashValue = { 185, 203, 236, 22, 3, 228, 27, 130, 87, 23, 244, 15, 87, 88, 14, 43, 37, 61, 106, 224, 81, 172, 224, 211, 104, 85, 194, 197, 194, 25, 120, 217 };

            //This is the string that corresponds to the previous hash value.
            string messageString = "This is the original message!";

            byte[] compareHashValue;

            //Create a new instance of the UnicodeEncoding class to
            //convert the string into an array of Unicode bytes.
            UnicodeEncoding ue = new UnicodeEncoding();

            //Convert the string into an array of bytes.
            byte[] messageBytes = ue.GetBytes(messageString);

            //Create a new instance of the SHA256 class to create
            //the hash value.
            SHA256 shHash = SHA256.Create();

            //Create the hash value from the array of bytes.
            compareHashValue = shHash.ComputeHash(messageBytes);

            bool same = true;

            //Compare the values of the two byte arrays.
            for (int x = 0; x < sentHashValue.Length; x++)
            {
                if (sentHashValue[x] != compareHashValue[x])
                {
                    same = false;
                }
            }
            //Display whether or not the hash values are the same.
            if (same)
            {
                Console.WriteLine("The hash codes match.");
            }
            else
            {
                Console.WriteLine("The hash codes do not match.");
            }
        }
    }
    public class MemoryProtectionSample
    {
        public static void Main()
        {
            Run();
        }

        public static void Run()
        {
            try
            {

                ///////////////////////////////
                //
                // Memory Encryption - ProtectedMemory
                //
                ///////////////////////////////

                // Create the original data to be encrypted (The data length should be a multiple of 16).
                byte[] toEncrypt = UnicodeEncoding.ASCII.GetBytes("ThisIsSomeData16");

                Console.WriteLine("Original data: " + UnicodeEncoding.ASCII.GetString(toEncrypt));
                Console.WriteLine("Encrypting...");

                // Encrypt the data in memory.
                EncryptInMemoryData(toEncrypt, MemoryProtectionScope.SameLogon);

                Console.WriteLine("Encrypted data: " + UnicodeEncoding.ASCII.GetString(toEncrypt));
                Console.WriteLine("Decrypting...");

                // Decrypt the data in memory.
                DecryptInMemoryData(toEncrypt, MemoryProtectionScope.SameLogon);

                Console.WriteLine("Decrypted data: " + UnicodeEncoding.ASCII.GetString(toEncrypt));

                ///////////////////////////////
                //
                // Data Encryption - ProtectedData
                //
                ///////////////////////////////

                // Create the original data to be encrypted
                toEncrypt = UnicodeEncoding.ASCII.GetBytes("This is some data of any length.");

                // Create a file.
                FileStream fStream = new FileStream("Data.dat", FileMode.OpenOrCreate);

                // Create some random entropy.
                byte[] entropy = CreateRandomEntropy();

                Console.WriteLine();
                Console.WriteLine("Original data: " + UnicodeEncoding.ASCII.GetString(toEncrypt));
                Console.WriteLine("Encrypting and writing to disk...");

                // Encrypt a copy of the data to the stream.
                int bytesWritten = EncryptDataToStream(toEncrypt, entropy, DataProtectionScope.CurrentUser, fStream);

                fStream.Close();

                Console.WriteLine("Reading data from disk and decrypting...");

                // Open the file.
                fStream = new FileStream("Data.dat", FileMode.Open);

                // Read from the stream and decrypt the data.
                byte[] decryptData = DecryptDataFromStream(entropy, DataProtectionScope.CurrentUser, fStream, bytesWritten);

                fStream.Close();

                Console.WriteLine("Decrypted data: " + UnicodeEncoding.ASCII.GetString(decryptData));
            }
            catch (Exception e)
            {
                Console.WriteLine("ERROR: " + e.Message);
            }
        }

        public static void EncryptInMemoryData(byte[] Buffer, MemoryProtectionScope Scope)
        {
            if (Buffer == null)
                throw new ArgumentNullException("Buffer");
            if (Buffer.Length <= 0)
                throw new ArgumentException("Buffer");

            // Encrypt the data in memory. The result is stored in the same array as the original data.
            ProtectedMemory.Protect(Buffer, Scope);
        }

        public static void DecryptInMemoryData(byte[] Buffer, MemoryProtectionScope Scope)
        {
            if (Buffer == null)
                throw new ArgumentNullException("Buffer");
            if (Buffer.Length <= 0)
                throw new ArgumentException("Buffer");

            // Decrypt the data in memory. The result is stored in the same array as the original data.
            ProtectedMemory.Unprotect(Buffer, Scope);
        }

        public static byte[] CreateRandomEntropy()
        {
            // Create a byte array to hold the random value.
            byte[] entropy = new byte[16];

            // Create a new instance of the RNGCryptoServiceProvider.
            // Fill the array with a random value.
            new RNGCryptoServiceProvider().GetBytes(entropy);

            // Return the array.
            return entropy;
        }

        public static int EncryptDataToStream(byte[] Buffer, byte[] Entropy, DataProtectionScope Scope, Stream S)
        {
            if (Buffer == null)
                throw new ArgumentNullException("Buffer");
            if (Buffer.Length <= 0)
                throw new ArgumentException("Buffer");
            if (Entropy == null)
                throw new ArgumentNullException("Entropy");
            if (Entropy.Length <= 0)
                throw new ArgumentException("Entropy");
            if (S == null)
                throw new ArgumentNullException("S");

            int length = 0;

            // Encrypt the data and store the result in a new byte array. The original data remains unchanged.
            byte[] encryptedData = ProtectedData.Protect(Buffer, Entropy, Scope);

            // Write the encrypted data to a stream.
            if (S.CanWrite && encryptedData != null)
            {
                S.Write(encryptedData, 0, encryptedData.Length);

                length = encryptedData.Length;
            }

            // Return the length that was written to the stream.
            return length;
        }

        public static byte[] DecryptDataFromStream(byte[] Entropy, DataProtectionScope Scope, Stream S, int Length)
        {
            if (S == null)
                throw new ArgumentNullException("S");
            if (Length <= 0)
                throw new ArgumentException("Length");
            if (Entropy == null)
                throw new ArgumentNullException("Entropy");
            if (Entropy.Length <= 0)
                throw new ArgumentException("Entropy");

            byte[] inBuffer = new byte[Length];
            byte[] outBuffer;

            // Read the encrypted data from a stream.
            if (S.CanRead)
            {
                S.Read(inBuffer, 0, Length);

                outBuffer = ProtectedData.Unprotect(inBuffer, Entropy, Scope);
            }
            else
            {
                throw new IOException("Could not read the stream.");
            }

            // Return the length that was written to the stream.
            return outBuffer;
        }
    }

    class SmartCardSign
    {
        static void Run()
        {
            // To idendify the Smart Card CryptoGraphic Providers on your
            // computer, use the Microsoft Registry Editor (Regedit.exe).
            // The available Smart Card CryptoGraphic Providers are listed
            // in HKEY_LOCAL_MACHINE\Software\Microsoft\Cryptography\Defaults\Provider.

            // Create a new CspParameters object that identifies a
            // Smart Card CryptoGraphic Provider.
            // The 1st parameter comes from HKEY_LOCAL_MACHINE\Software\Microsoft\Cryptography\Defaults\Provider Types.
            // The 2nd parameter comes from HKEY_LOCAL_MACHINE\Software\Microsoft\Cryptography\Defaults\Provider.
            CspParameters csp = new CspParameters(1, "Schlumberger Cryptographic Service Provider");
            csp.Flags = CspProviderFlags.UseDefaultKeyContainer;

            // Initialize an RSACryptoServiceProvider object using
            // the CspParameters object.
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(csp);

            // Create some data to sign.
            byte[] data = new byte[] { 0, 1, 2, 3, 4, 5, 6, 7 };

            Console.WriteLine("Data			: " + BitConverter.ToString(data));

            // Sign the data using the Smart Card CryptoGraphic Provider.
            byte[] sig = rsa.SignData(data, "SHA1");

            Console.WriteLine("Signature	: " + BitConverter.ToString(sig));

            // Verify the data using the Smart Card CryptoGraphic Provider.
            bool verified = rsa.VerifyData(data, "SHA1", sig);

            Console.WriteLine("Verified		: " + verified);
        }
    }
    
    //funzione che permetterebbe di essere intercettati
    class DecryptWrong //Wrong
    { 

        private byte[] DecryptCookie(string cookieName)
        {
            HttpCookie cookie = Request.Cookies[cookieName];

            if (cookie == null)
            {
                return null;
            }

            using (ICryptoTransform decryptor = _aes.CreateDecryptor())
            using (MemoryStream memoryStream = new MemoryStream())
            using (CryptoStream cryptoStream =
                new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Write))
            {
                byte[] readCookie = Convert.FromBase64String(cookie.Value);
                cryptoStream.Write(readCookie, 0, readCookie.Length);
                cryptoStream.FlushFinalBlock();
                return memoryStream.ToArray();
            }
        }
    }


    //funzione che permetterebbe di essere intercettati
    static class Decrypt
    {

    }
    public enum AeCipher : byte
    {
        Unknown,
        Aes256CbcPkcs7,
    }

    public enum AeMac : byte
    {
        Unknown,
        HMACSHA256,
        HMACSHA384,
    }

    /// <summary>
    /// Provides extension methods to make HashAlgorithm look like .NET Core's
    /// IncrementalHash
    /// </summary>
    internal static class IncrementalHashExtensions
    {
        public static void AppendData(this HashAlgorithm hash, byte[] data)
        {
            hash.TransformBlock(data, 0, data.Length, null, 0);
        }

        public static void AppendData(
            this HashAlgorithm hash,
            byte[] data,
            int offset,
            int length)
        {
            hash.TransformBlock(data, offset, length, null, 0);
        }

        public static byte[] GetHashAndReset(this HashAlgorithm hash)
        {
            hash.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
            return hash.Hash;
        }
    }

    public static partial class AuthenticatedEncryption
        {
            /// <summary>
            /// Use <paramref name="masterKey"/> to derive two keys (one cipher, one HMAC)
            /// to provide authenticated encryption for <paramref name="message"/>.
            /// </summary>
            /// <param name="masterKey">The master key from which other keys derive.</param>
            /// <param name="message">The message to encrypt</param>
            /// <returns>
            /// A concatenation of
            /// [cipher algorithm+chainmode+padding][mac algorithm][authtag][IV][ciphertext],
            /// suitable to be passed to <see cref="Decrypt"/>.
            /// </returns>
            /// <remarks>
            /// <paramref name="masterKey"/> should be a 128-bit (or bigger) value generated
            /// by a secure random number generator, such as the one returned from
            /// <see cref="RandomNumberGenerator.Create()"/>.
            /// This implementation chooses to block deficient inputs by length, but does not
            /// make any attempt at discerning the randomness of the key.
            ///
            /// If the master key is being input by a prompt (like a password/passphrase)
            /// then it should be properly turned into keying material via a Key Derivation
            /// Function like PBKDF2, represented by Rfc2898DeriveBytes. A 'password' should
            /// never be simply turned to bytes via an Encoding class and used as a key.
            /// </remarks>
            public static byte[] Encrypt(byte[] masterKey, byte[] message)
            {
                if (masterKey == null)
                    throw new ArgumentNullException(nameof(masterKey));
                if (masterKey.Length < 16)
                    throw new ArgumentOutOfRangeException(
                        nameof(masterKey),
                        "Master Key must be at least 128 bits (16 bytes)");
                if (message == null)
                    throw new ArgumentNullException(nameof(message));

                // First, choose an encryption scheme.
                AeCipher aeCipher = AeCipher.Aes256CbcPkcs7;

                // Second, choose an authentication (message integrity) scheme.
                //
                // In this example we use the master key length to change from HMACSHA256 to
                // HMACSHA384, but that is completely arbitrary. This mostly represents a
                // "cryptographic needs change over time" scenario.
                AeMac aeMac = masterKey.Length < 48 ? AeMac.HMACSHA256 : AeMac.HMACSHA384;

                // It's good to be able to identify what choices were made when a message was
                // encrypted, so that the message can later be decrypted. This allows for
                // future versions to add support for new encryption schemes, but still be
                // able to read old data. A practice known as "cryptographic agility".
                //
                // This is similar in practice to PKCS#7 messaging, but this uses a
                // private-scoped byte rather than a public-scoped Object IDentifier (OID).
                // Please note that the scheme in this example adheres to no particular
                // standard, and is unlikely to survive to a more complete implementation in
                // the .NET Framework.
                //
                // You may be well-served by prepending a version number byte to this
                // message, but may want to avoid the value 0x30 (the leading byte value for
                // DER-encoded structures such as X.509 certificates and PKCS#7 messages).
                byte[] algorithmChoices = { (byte)aeCipher, (byte)aeMac };
                byte[] iv;
                byte[] cipherText;
                byte[] tag;

                // Using our algorithm choices, open an HMAC (as an authentication tag
                // generator) and a SymmetricAlgorithm which use different keys each derived
                // from the same master key.
                //
                // A custom implementation may very well have distinctly managed secret keys
                // for the MAC and cipher, this example merely demonstrates the master to
                // derived key methodology to encourage key separation from the MAC and
                // cipher keys.
                using (HMAC tagGenerator = GetMac(aeMac, masterKey))
                {
                    using (SymmetricAlgorithm cipher = GetCipher(aeCipher, masterKey))
                    using (ICryptoTransform encryptor = cipher.CreateEncryptor())
                    {
                        // Since no IV was provided, a random one has been generated
                        // during the call to CreateEncryptor.
                        //
                        // But note that it only does the auto-generation once. If the cipher
                        // object were used again, a call to GenerateIV would have been
                        // required.
                        iv = cipher.IV;

                        cipherText = Transform(encryptor, message, 0, message.Length);
                    }

                    // The IV and ciphertest both need to be included in the MAC to prevent
                    // tampering.
                    //
                    // By including the algorithm identifiers, we have technically moved from
                    // simple Authenticated Encryption (AE) to Authenticated Encryption with
                    // Additional Data (AEAD). By including the algorithm identifiers in the
                    // MAC, it becomes harder for an attacker to change them as an attempt to
                    // perform a downgrade attack.
                    //
                    // If you've added a data format version field, it can also be included
                    // in the MAC to further inhibit an attacker's options for confusing the
                    // data processor into believing the tampered message is valid.
                    tagGenerator.AppendData(algorithmChoices);
                    tagGenerator.AppendData(iv);
                    tagGenerator.AppendData(cipherText);
                    tag = tagGenerator.GetHashAndReset();
                }

                // Build the final result as the concatenation of everything except the keys.
                int totalLength =
                    algorithmChoices.Length +
                    tag.Length +
                    iv.Length +
                    cipherText.Length;

                byte[] output = new byte[totalLength];
                int outputOffset = 0;

                Append(algorithmChoices, output, ref outputOffset);
                Append(tag, output, ref outputOffset);
                Append(iv, output, ref outputOffset);
                Append(cipherText, output, ref outputOffset);

                Debug.Assert(outputOffset == output.Length);
                return output;
            }

            /// <summary>
            /// Reads a message produced by <see cref="Encrypt"/> after verifying it hasn't
            /// been tampered with.
            /// </summary>
            /// <param name="masterKey">The master key from which other keys derive.</param>
            /// <param name="cipherText">
            /// The output of <see cref="Encrypt"/>: a concatenation of a cipher ID, mac ID,
            /// authTag, IV, and cipherText.
            /// </param>
            /// <returns>The decrypted content.</returns>
            /// <exception cref="ArgumentNullException">
            /// <paramref name="masterKey"/> is <c>null</c>.
            /// </exception>
            /// <exception cref="ArgumentNullException">
            /// <paramref name="cipherText"/> is <c>null</c>.
            /// </exception>
            /// <exception cref="CryptographicException">
            /// <paramref name="cipherText"/> identifies unknown algorithms, is not long
            /// enough, fails a data integrity check, or fails to decrypt.
            /// </exception>
            /// <remarks>
            /// <paramref name="masterKey"/> should be a 128-bit (or larger) value
            /// generated by a secure random number generator, such as the one returned from
            /// <see cref="RandomNumberGenerator.Create()"/>. This implementation chooses to
            /// block deficient inputs by length, but doesn't make any attempt at
            /// discerning the randomness of the key.
            ///
            /// If the master key is being input by a prompt (like a password/passphrase),
            /// then it should be properly turned into keying material via a Key Derivation
            /// Function like PBKDF2, represented by Rfc2898DeriveBytes. A 'password' should
            /// never be simply turned to bytes via an Encoding class and used as a key.
            /// </remarks>
            public static byte[] Decrypt(byte[] masterKey, byte[] cipherText)
            {
                // This example continues the .NET practice of throwing exceptions for
                // failures. If you consider message tampering to be normal (and thus
                // "not exceptional") behavior, you may like the signature
                // bool Decrypt(byte[] messageKey, byte[] cipherText, out byte[] message)
                // better.
                if (masterKey == null)
                    throw new ArgumentNullException(nameof(masterKey));
                if (masterKey.Length < 16)
                    throw new ArgumentOutOfRangeException(
                        nameof(masterKey),
                        "Master Key must be at least 128 bits (16 bytes)");
                if (cipherText == null)
                    throw new ArgumentNullException(nameof(cipherText));

                // The format of this message is assumed to be public, so there's no harm in
                // saying ahead of time that the message makes no sense.
                if (cipherText.Length < 2)
                {
                    throw new CryptographicException();
                }

                // Use the message algorithm headers to determine what cipher algorithm and
                // MAC algorithm are going to be used. Since the same Key Derivation
                // Functions (KDFs) are being used in Decrypt as Encrypt, the keys are also
                // the same.
                AeCipher aeCipher = (AeCipher)cipherText[0];
                AeMac aeMac = (AeMac)cipherText[1];

                using (SymmetricAlgorithm cipher = GetCipher(aeCipher, masterKey))
                using (HMAC tagGenerator = GetMac(aeMac, masterKey))
                {
                    int blockSizeInBytes = cipher.BlockSize / 8;
                    int tagSizeInBytes = tagGenerator.HashSize / 8;
                    int headerSizeInBytes = 2;
                    int tagOffset = headerSizeInBytes;
                    int ivOffset = tagOffset + tagSizeInBytes;
                    int cipherTextOffset = ivOffset + blockSizeInBytes;
                    int cipherTextLength = cipherText.Length - cipherTextOffset;
                    int minLen = cipherTextOffset + blockSizeInBytes;

                    // Again, the minimum length is still assumed to be public knowledge,
                    // nothing has leaked out yet. The minimum length couldn't just be calculated
                    // without reading the header.
                    if (cipherText.Length < minLen)
                    {
                        throw new CryptographicException();
                    }

                    // It's very important that the MAC be calculated and verified before
                    // proceeding to decrypt the ciphertext, as this prevents any sort of
                    // information leaking out to an attacker.
                    //
                    // Don't include the tag in the calculation, though.

                    // First, everything before the tag (the cipher and MAC algorithm ids)
                    tagGenerator.AppendData(cipherText, 0, tagOffset);

                    // Skip the data before the tag and the tag, then read everything that
                    // remains.
                    tagGenerator.AppendData(
                        cipherText,
                        tagOffset + tagSizeInBytes,
                        cipherText.Length - tagSizeInBytes - tagOffset);

                    byte[] generatedTag = tagGenerator.GetHashAndReset();

                    // The time it took to get to this point has so far been a function only
                    // of the length of the data, or of non-encrypted values (e.g. it could
                    // take longer to prepare the *key* for the HMACSHA384 MAC than the
                    // HMACSHA256 MAC, but the algorithm choice wasn't a secret).
                    //
                    // If the verification of the authentication tag aborts as soon as a
                    // difference is found in the byte arrays then your program may be
                    // acting as a timing oracle which helps an attacker to brute-force the
                    // right answer for the MAC. So, it's very important that every possible
                    // "no" (2^256-1 of them for HMACSHA256) be evaluated in as close to the
                    // same amount of time as possible. For this, we call CryptographicEquals
                    if (!CryptographicEquals(
                        generatedTag,
                        0,
                        cipherText,
                        tagOffset,
                        tagSizeInBytes))
                    {
                        // Assuming every tampered message (of the same length) took the same
                        // amount of time to process, we can now safely say
                        // "this data makes no sense" without giving anything away.
                        throw new CryptographicException();
                    }

                    // Restore the IV into the symmetricAlgorithm instance.
                    byte[] iv = new byte[blockSizeInBytes];
                    Buffer.BlockCopy(cipherText, ivOffset, iv, 0, iv.Length);
                    cipher.IV = iv;

                    using (ICryptoTransform decryptor = cipher.CreateDecryptor())
                    {
                        return Transform(
                            decryptor,
                            cipherText,
                            cipherTextOffset,
                            cipherTextLength);
                    }
                }
            }

            private static byte[] Transform(
                ICryptoTransform transform,
                byte[] input,
                int inputOffset,
                int inputLength)
            {
                // Many of the implementations of ICryptoTransform report true for
                // CanTransformMultipleBlocks, and when the entire message is available in
                // one shot this saves on the allocation of the CryptoStream and the
                // intermediate structures it needs to properly chunk the message into blocks
                // (since the underlying stream won't always return the number of bytes
                // needed).
                if (transform.CanTransformMultipleBlocks)
                {
                    return transform.TransformFinalBlock(input, inputOffset, inputLength);
                }

                // If our transform couldn't do multiple blocks at once, let CryptoStream
                // handle the chunking.
                using (MemoryStream messageStream = new MemoryStream())
                using (CryptoStream cryptoStream =
                    new CryptoStream(messageStream, transform, CryptoStreamMode.Write))
                {
                    cryptoStream.Write(input, inputOffset, inputLength);
                    cryptoStream.FlushFinalBlock();
                    return messageStream.ToArray();
                }
            }

            /// <summary>
            /// Open a properly configured <see cref="SymmetricAlgorithm"/> conforming to the
            /// scheme identified by <paramref name="aeCipher"/>.
            /// </summary>
            /// <param name="aeCipher">The cipher mode to open.</param>
            /// <param name="masterKey">The master key from which other keys derive.</param>
            /// <returns>
            /// A SymmetricAlgorithm object with the right key, cipher mode, and padding
            /// mode; or <c>null</c> on unknown algorithms.
            /// </returns>
            private static SymmetricAlgorithm GetCipher(AeCipher aeCipher, byte[] masterKey)
            {
                SymmetricAlgorithm symmetricAlgorithm;

                switch (aeCipher)
                {
                    case AeCipher.Aes256CbcPkcs7:
                        symmetricAlgorithm = Aes.Create();
                        // While 256-bit, CBC, and PKCS7 are all the default values for these
                        // properties, being explicit helps comprehension more than it hurts
                        // performance.
                        symmetricAlgorithm.KeySize = 256;
                        symmetricAlgorithm.Mode = CipherMode.CBC;
                        symmetricAlgorithm.Padding = PaddingMode.PKCS7;
                        break;
                    default:
                        // An algorithm we don't understand
                        throw new CryptographicException();
                }

                // Instead of using the master key directly, derive a key for our chosen
                // HMAC algorithm based upon the master key.
                //
                // Since none of the symmetric encryption algorithms currently in .NET
                // support key sizes greater than 256-bit, we can use HMACSHA256 with
                // NIST SP 800-108 5.1 (Counter Mode KDF) to derive a value that is
                // no smaller than the key size, then Array.Resize to trim it down as
                // needed.

                using (HMAC hmac = new HMACSHA256(masterKey))
                {
                    // i=1, Label=ASCII(cipher)
                    byte[] cipherKey = hmac.ComputeHash(
                        new byte[] { 1, 99, 105, 112, 104, 101, 114 });

                    // Resize the array to the desired keysize. KeySize is in bits,
                    // and Array.Resize wants the length in bytes.
                    Array.Resize(ref cipherKey, symmetricAlgorithm.KeySize / 8);

                    symmetricAlgorithm.Key = cipherKey;
                }

                return symmetricAlgorithm;
            }

            /// <summary>
            /// Open a properly configured <see cref="HMAC"/> conforming to the scheme
            /// identified by <paramref name="aeMac"/>.
            /// </summary>
            /// <param name="aeMac">The message authentication mode to open.</param>
            /// <param name="masterKey">The master key from which other keys derive.</param>
            /// <returns>
            /// An HMAC object with the proper key, or <c>null</c> on unknown algorithms.
            /// </returns>
            private static HMAC GetMac(AeMac aeMac, byte[] masterKey)
            {
                HMAC hmac;

                switch (aeMac)
                {
                    case AeMac.HMACSHA256:
                        hmac = new HMACSHA256();
                        break;
                    case AeMac.HMACSHA384:
                        hmac = new HMACSHA384();
                        break;
                    default:
                        // An algorithm we don't understand
                        throw new CryptographicException();
                }

                // Instead of using the master key directly, derive a key for our chosen
                // HMAC algorithm based upon the master key.
                // Since the output size of the HMAC is the same as the ideal key size for
                // the HMAC, we can use the master key over a fixed input once to perform
                // NIST SP 800-108 5.1 (Counter Mode KDF):
                hmac.Key = masterKey;

                // i=1, Context=ASCII(MAC)
                byte[] newKey = hmac.ComputeHash(new byte[] { 1, 77, 65, 67 });

                hmac.Key = newKey;
                return hmac;
            }

            // A simple helper method to ensure that the offset (writePos) always moves
            // forward with new data.
            private static void Append(byte[] newData, byte[] combinedData, ref int writePos)
            {
                Buffer.BlockCopy(newData, 0, combinedData, writePos, newData.Length);
                writePos += newData.Length;
            }

            /// <summary>
            /// Compare the contents of two arrays in an amount of time which is only
            /// dependent on <paramref name="length"/>.
            /// </summary>
            /// <param name="a">An array to compare to <paramref name="b"/>.</param>
            /// <param name="aOffset">
            /// The starting position within <paramref name="a"/> for comparison.
            /// </param>
            /// <param name="b">An array to compare to <paramref name="a"/>.</param>
            /// <param name="bOffset">
            /// The starting position within <paramref name="b"/> for comparison.
            /// </param>
            /// <param name="length">
            /// The number of bytes to compare between <paramref name="a"/> and
            /// <paramref name="b"/>.</param>
            /// <returns>
            /// <c>true</c> if both <paramref name="a"/> and <paramref name="b"/> have
            /// sufficient length for the comparison and all of the applicable values are the
            /// same in both arrays; <c>false</c> otherwise.
            /// </returns>
            /// <remarks>
            /// An "insufficient data" <c>false</c> response can happen early, but otherwise
            /// a <c>true</c> or <c>false</c> response take the same amount of time.
            /// </remarks>
            [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
            private static bool CryptographicEquals(
                byte[] a,
                int aOffset,
                byte[] b,
                int bOffset,
                int length)
            {
                Debug.Assert(a != null);
                Debug.Assert(b != null);
                Debug.Assert(length >= 0);

                int result = 0;

                if (a.Length - aOffset < length || b.Length - bOffset < length)
                {
                    return false;
                }

                unchecked
                {
                    for (int i = 0; i < length; i++)
                    {
                        // Bitwise-OR of subtraction has been found to have the most
                        // stable execution time.
                        //
                        // This cannot overflow because bytes are 1 byte in length, and
                        // result is 4 bytes.
                        // The OR propagates all set bytes, so the differences are only
                        // present in the lowest byte.
                        result = result | (a[i + aOffset] - b[i + bOffset]);
                    }
                }

                return result == 0;
            }
        }


    internal class HttpCookie
    {
        public string Value { get; internal set; }
    }


    public class EncryptedData
    {
        public object Type { get; internal set; }
        public EncryptionMethod EncryptionMethod { get; internal set; }

        internal void LoadXml(XmlElement encryptedElement)
        {
            throw new NotImplementedException();
        }
    }

    public class EncryptedXml
    {
        private object doc;

        public EncryptedXml()
        {
        }

        public EncryptedXml(object doc)
        {
            this.doc = doc;
        }

        public static object XmlEncElementUrl { get; internal set; }
        public static string XmlEncAES256Url { get; internal set; }

        internal static void ReplaceElement(XmlElement elementToEncrypt, EncryptedData edElement, bool v)
        {
            throw new NotImplementedException();
        }

        internal void AddKeyNameMapping(object keyName, object alg)
        {
            throw new NotImplementedException();
        }

        internal byte[] DecryptData(EncryptedData edElement, object alg)
        {
            throw new NotImplementedException();
        }

        internal void DecryptDocument()
        {
            throw new NotImplementedException();
        }

        internal byte[] EncryptData(XmlElement elementToEncrypt, SymmetricAlgorithm key, bool v)
        {
            throw new NotImplementedException();
        }

        internal void ReplaceData(XmlElement encryptedElement, byte[] rgbOutput)
        {
            throw new NotImplementedException();
        }
    }


    public class EncryptionMethod
    {
        private string encryptionMethod;

        public EncryptionMethod(string encryptionMethod)
        {
            this.encryptionMethod = encryptionMethod;
        }
    }

}

