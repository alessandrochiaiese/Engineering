using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;

namespace IntelligencBook.Window
{
    public class Explorer
    {
        void UnionFileCsv(string rootpath, string outfilepath, bool removefirstline) => UnionFile(rootpath, "csv", outfilepath, true);

        void UnionFile(string rootpath, string extension, string outfilepath, bool removefirstline)
        {
            DirectoryInfo d = new DirectoryInfo(rootpath);//Assuming Test is your Folder
            FileInfo[] Files = d.GetFiles("*." + extension); //Getting .txt .csv files
            List<string> files = new List<string>();

            foreach (FileInfo file in Files)
                files.Add(rootpath + file.Name);

            string firstline = File.ReadAllLines(files[0]).AsEnumerable().FirstOrDefault();

            File.WriteAllText(outfilepath, firstline);
            List<string> rows = new List<string>();
            for (int i = 0; i <= files.Count() - 1; i++)
            {
                List<string> ros = File.ReadAllLines(files[i]).Distinct().ToList();
                if (removefirstline)
                    ros.Remove(firstline);

                File.AppendAllLines(outfilepath, ros);
            }
        }
        public static bool IsPathDirectory(string path)
        {
            if (path == null) throw new ArgumentNullException("path");
            path = path.Trim();

            if (Directory.Exists(path))
                return true;

            if (File.Exists(path))
                return false;

            // neither file nor directory exists. guess intention

            // if has trailing slash then it's a directory
            if (new[] { "\\", "/" }.Any(x => path.EndsWith(x)))
                return true; // ends with slash

            // if has extension then its a file; directory otherwise
            return string.IsNullOrWhiteSpace(Path.GetExtension(path));
        }

        //Get path of any file in directory of this project by name or last part of a path and dot and extension
        public static string GetPathFile(string name, string ext) => Path.Combine((new System.Uri(Assembly.GetExecutingAssembly().CodeBase)).AbsolutePath.Split(new string[] { "/bin" }, StringSplitOptions.None)[0]
                          , name + "." + ext); //ex: ..,"@/Images/test.png");


        public static string[] GetInnerFiles(string path, string ext) => Directory.GetFiles(path, "*." + ext, SearchOption.TopDirectoryOnly);

        public static void Append(string path, string text)
        {
            // This text is always added, making the file longer over time
            // if it is not deleted.
            using (StreamWriter sw = File.AppendText(path))
                sw.WriteLine(text);
        }
        public static void CreateAppend(string path, string text)
        {
            // This text is added only once to the file.
            if (!File.Exists(path))
            {
                // Create a file.
                using (StreamWriter sw = File.CreateText(path))
                {
                    sw.WriteLine(text);
                }
            }
        }
        public static void Read(string path, string text)
        {

            // Open the file to read from.
            using (StreamReader sr = File.OpenText(path))
            {
                string s = "";
                while ((s = sr.ReadLine()) != null)
                {
                    Console.WriteLine(s);
                }
            }
        }
        static void FindInDir(DirectoryInfo dir, string pattern, bool recursive, ref List<string> FileNames)
        {
            foreach (FileInfo file in dir.GetFiles(pattern))
            {
                FileNames.Add(file.FullName);
            }
            if (recursive)
            {
                foreach (DirectoryInfo subdir in dir.GetDirectories())
                {
                    FindInDir(subdir, pattern, recursive, ref FileNames);
                }
            }
        }

        static public List<string> Find(string dir, string pattern, bool recursive)
        {
            List<string> FileNames = new List<string>();
            FindInDir(new DirectoryInfo(dir), pattern, recursive, ref FileNames);
            return FileNames;
        }


        public static string DirectoryProgramUsage(string file)
        {
            return System.IO.Directory.
                GetParent(Environment.CurrentDirectory).
                Parent.FullName + "\\" + file;
        }

        public static void WriteListinTxt(string path, List<string> list)
        {
            using (System.IO.StreamWriter file = new System.IO.StreamWriter(path, true))
            {
                foreach (string li in list)
                    file.WriteLine(li);
            }
        }
        public static List<string> UnionFileTxt(string patha, string pathb)
        {
            List<string> outputs = new List<string>() { };
            outputs.AddRange(File.ReadLines(patha).ToList());
            outputs.AddRange(File.ReadLines(pathb).ToList());
            return outputs.Distinct().OrderBy(x => x).ToList();
        }
  

        //****************************************************************************
        public static string FileOrDirectory(string path)
        {
            bool IsFile = false;
            bool IsDirectory = false;

            try
            {
                string[] subfolders = new string[] { };

                subfolders = Directory.GetDirectories(path);

                IsDirectory = true;
                IsFile = false;
            }
            catch (System.IO.IOException)
            {
                IsDirectory = false;
                IsFile = true;
            }

            //detect whether its a directory or file
            FileAttributes attr = File.GetAttributes(@"c:\Temp");
            if ((attr & FileAttributes.Directory) == FileAttributes.Directory)
                return "directory";
            else if (attr.HasFlag(FileAttributes.Directory))
                return "directory";
            else
                return "file";
        }
        public static void ShowFileInfo(string path)
        {
            System.IO.FileInfo fInfo = new System.IO.FileInfo(@path);

            Console.WriteLine("Name:              {0}", fInfo.Name);
            Console.WriteLine("Extension:         {0}", fInfo.Extension);
            Console.WriteLine("FullName:          {0}", fInfo.FullName);
            Console.WriteLine("Exists:            {0}", fInfo.Exists);
            Console.WriteLine("Directory:         {0}", fInfo.Directory);
            Console.WriteLine("DirectoryName:     {0}", fInfo.DirectoryName);
            Console.WriteLine("IsReadOnly:        {0}", fInfo.IsReadOnly);
            Console.WriteLine("Creation Time:     {0}", fInfo.CreationTime);
            Console.WriteLine("LastAccessTime:    {0}", fInfo.LastAccessTime);
            Console.WriteLine("LastWriteTime:     {0}", fInfo.LastWriteTime);
            Console.WriteLine("CreationTimeUtc:   {0}", fInfo.CreationTimeUtc);
            Console.WriteLine("LastAccessTimeUtc: {0}", fInfo.LastAccessTimeUtc);
            Console.WriteLine("LastWriteTimeUtc:  {0}", fInfo.LastWriteTimeUtc);
            Console.WriteLine("Length:            {0}", fInfo.Length);
        }

        public static void ShowAttributeFile(string file)
        {
            FileVersionInfo info = FileVersionInfo.GetVersionInfo(@file);
            // Resituisce la versione in un'unica stringa
            Console.WriteLine(info.FileVersion);
            // Restituisce le quattro versioni
            Console.WriteLine(
                info.FileMajorPart + " - " +
                info.FileMinorPart + " - " +
                info.FileBuildPart + " - " +
                info.FilePrivatePart);
        }

        public static void CopyDirectory(System.IO.DirectoryInfo source, System.IO.DirectoryInfo destination)
        {
            if (!destination.Exists)
            {
                destination.Create();
            }

            // Copia tutti i file
            System.IO.FileInfo[] files = source.GetFiles();
            foreach (System.IO.FileInfo file in files)
            {
                file.CopyTo(System.IO.Path.Combine(destination.FullName,
                    file.Name));
            }

            // Processa le sottodirectory
            System.IO.DirectoryInfo[] dirs = source.GetDirectories();
            foreach (System.IO.DirectoryInfo dir in dirs)
            {
                // Directory di destinazione
                string destinationDir = System.IO.Path.Combine(destination.FullName, dir.Name);

                // Richiama la funzione stessa ricorsivamente
                CopyDirectory(dir, new System.IO.DirectoryInfo(destinationDir));
            }
        }

        public static List<string> GetListFileInDirectory(string path)
        {
            List<string> outputs = new List<string>();
            System.IO.DirectoryInfo dInfo = new System.IO.DirectoryInfo(path);
            System.IO.FileInfo[] files = dInfo.GetFiles("*.txt");
            foreach (System.IO.FileInfo file in files)
            {
                outputs.Add(file.Name);
            }
            return outputs;
        }
    }
}
