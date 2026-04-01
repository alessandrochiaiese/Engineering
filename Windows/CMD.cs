using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligencBook.Window
{
    public class CMD
    {
        Dictionary<string, string> keys = InizializeKeys();

        private static Dictionary<string, string> InizializeKeys()
        {
            Dictionary<string, string> keys = new Dictionary<string, string>();
            keys.Add("ASSOC", "Visualizza o modifica le associazioni alle estensioni dei file.");
            keys.Add("ATTRIB", "Visualizza o modifica gli attributi del file.");
            keys.Add("BREAK", "Attiva o disattiva il controllo esteso di CTRL+C.");
            keys.Add("BCDEDIT", "Imposta le proprietà nel database di avvio per il controllo del caricamento avvio.");
            keys.Add("CACLS", "Visualizza o modifica gli elenchi di controllo di accesso (ACL) dei file.");
            keys.Add("CALL", "Richiama un programma batch da un altro.");
            keys.Add("CD", "Visualizza il nome della directory corrente o consente di passare a un'altra directory.");
            keys.Add("CHCP", "Visualizza o imposta il numero di tabella codici attiva.");
            keys.Add("CHDIR", "Visualizza il nome della directory corrente o consente di passare a un'altra directory.");
            keys.Add("CHKDSK", "Controlla un disco e visualizza il relativo rapporto sullo stato.");
            keys.Add("CHKNTFS", "Visualizza o modifica la verifica di un disco durante l'avvio.");
            keys.Add("CLS", "Cancella lo schermo.");
            keys.Add("CMD", "Avvia una nuova istanza dell'interprete dei comandi di Windows.");
            keys.Add("COLOR", "Imposta i colori predefiniti in primo piano e dello sfondo della console.");
            keys.Add("COMP", "Confronta il contenuto di due file o di due gruppi di file.");
            keys.Add("COMPACT", "Visualizza o modifica la compressione di file su partizioni NTFS.");
            keys.Add("CONVERT", "Converte volumi FAT in NTFS.Non è possibile convertire l'unità in uso.");
            keys.Add("COPY", "Copia uno o più file in un'altra posizione.");
            keys.Add("DATE", "Visualizza o imposta la data.");
            keys.Add("DEL", "Elimina uno o più file.");
            keys.Add("DIR", "Visualizza un elenco di file e sottodirectory in una directory.");
            keys.Add("DISKPART", "Visualizza o configura le proprietà di Partizione disco.");
            keys.Add("DOSKEY", "Modifica righe di comando, richiama comandi di Windows e crea macro.");
            keys.Add("DRIVERQUERY", "Visualizza stato e proprietà del driver di dispositivo corrente.");
            keys.Add("ECHO", "Visualizza messaggi o attiva e disattiva la ripetizione a video dei comandi.");
            keys.Add("ENDLOCAL", "Termina la localizzazione di modifiche di ambiente in un file batch.");
            keys.Add("ERASE", "Elimina uno o più file.");
            keys.Add("EXIT", "Termina il programma CMD.EXE (interprete dei comandi).");
            keys.Add("FC", "Confronta due file o set di file e ne visualizza le differenze.");
            keys.Add("FIND", "Ricerca una stringa di testo in uno o più file.");
            keys.Add("FINDSTR", "Ricerca stringhe nei file.");
            keys.Add("FOR", "Esegue un comando specificato per ogni file in un set di file.");
            keys.Add("FORMAT", "Formatta un disco per l'utilizzo con Windows.");
            keys.Add("FSUTIL", "Visualizza o configura le proprietà del file system.");
            keys.Add("FTYPE", "Visualizza o modifica i tipi di file utilizzati nelle associazioni delle estensioni di file.");
            keys.Add("GOTO", " Indirizza l'interprete dei comandi di Windows a una riga con etichetta in un programma batch.");
            keys.Add("GPRESULT", "Visualizza le informazioni relative a Criteri di gruppo per il computer o l'utente.");
            keys.Add("GRAFTABL", "Abilita Windows alla visualizzazione di un set di caratteri estesi in modalità grafica.");
            keys.Add("HELP", "Fornisce informazioni della Guida per i comandi di Windows.");
            keys.Add("ICACLS", "Visualizza, modifica ed esegue il backup o il ripristino degli ACL per file e directory.");
            keys.Add("IF", "Esegue un'elaborazione condizionale in un programma batch.");
            keys.Add("LABEL", "Crea, cambia o elimina l'etichetta di volume di un disco.");
            keys.Add("MD", "Crea una directory.");
            keys.Add("MKDIR", "Crea una directory.");
            keys.Add("MKLINK", "Crea collegamenti simbolici e reali");
            keys.Add("MODE", "Configura un dispositivo di sistema.");
            keys.Add("MORE", "Visualizza l'output una schermata alla volta.");
            keys.Add("MOVE", "Sposta uno o più file da una directory a un'altra directory.");
            keys.Add("OPENFILES", "Visualizza i file aperti dagli utenti remoti per una determinata condivisione di file.");
            keys.Add("PATH", "Visualizza o imposta un percorso di ricerca per file eseguibili.");
            keys.Add("PAUSE", "Sospende l'elaborazione di un file batch e visualizza un messaggio.");
            keys.Add("POPD", "Ripristina il valore precedente della directory corrente salvato con PUSHD.");
            keys.Add("PRINT", "Stampa un file di testo.");
            keys.Add("PROMPT", "Cambia il prompt dei comandi di Windows.");
            keys.Add("PUSHD", "Salva la directory corrente e poi la cambia.");
            keys.Add("RD", "Rimuove una directory.");
            keys.Add("RECOVER", "Recupera le informazioni leggibili da un disco danneggiato o difettoso.");
            keys.Add("REM", "Registra commenti (note) in file batch o CONFIG.SYS.");
            keys.Add("REN", "Rinomina uno o più file.");
            keys.Add("RENAME", "Rinomina uno o più file.");
            keys.Add("REPLACE", "Sostituisce i file.");
            keys.Add("RMDIR", "Rimuove una directory.");
            keys.Add("ROBOCOPY", "Utilità avanzata per la copia di file e alberi di directory");
            keys.Add("SET", "Visualizza, imposta o rimuove variabili di ambiente di Windows.");
            keys.Add("SETLOCAL", "Inizia la localizzazione di modifiche di ambiente in un file batch.");
            keys.Add("SC", "Visualizza o configura i servizi (processi in background).");
            keys.Add("SCHTASKS", "Pianifica comandi e programmi da eseguire su un determinato computer.");
            keys.Add("SHIFT", "Modifica la posizione di parametri sostituibili in file batch.");
            keys.Add("SHUTDOWN", "Consente il corretto arresto del computer in modalità locale e remota.");
            keys.Add("SORT", "Ordina l'input.");
            keys.Add("START", "Avvia una finestra separata per l'esecuzione del programma o comando specificato.");
            keys.Add("SUBST", "Associa il percorso a una lettera di unità.");
            keys.Add("SYSTEMINFO", "Visualizza la configurazione e le proprietà specifiche del computer.");
            keys.Add("TASKLIST", "Visualizza tutte le attività in esecuzione inclusi i servizi.");
            keys.Add("TASKKILL", "Interrompe o arresta un processo o un'applicazione in esecuzione.");
            keys.Add("TIME", "Visualizza o imposta l'ora del sistema.");
            keys.Add("TITLE", "Imposta il titolo della finestra per una sessione CMD.EXE.");
            keys.Add("TREE", "Visualizza graficamente la struttura di directory di un'unità o percorso.");
            keys.Add("TYPE", "Visualizza il contenuto di un file di testo.");
            keys.Add("VER", "Visualizza la versione di Windows.");
            keys.Add("VERIFY", "Indica se effettuare o meno la verifica della corretta scrittura dei file sul disco.");
            keys.Add("VOL", "Visualizza l'etichetta di volume e il numero di serie del disco.");
            keys.Add("XCOPY", "Copia file e alberi di directory.");
            keys.Add("WMIC", "Visualizza le informazioni relative a WMI all'interno della shell dei comandi interattivi.");
            return keys;
        }

        public CMD()
        {
            try
            {
                Process cmd = new Process();
                cmd.StartInfo.FileName = "cmd.exe";
                cmd.StartInfo.RedirectStandardInput = true;
                cmd.StartInfo.RedirectStandardOutput = true;
                cmd.StartInfo.CreateNoWindow = true;
                cmd.StartInfo.UseShellExecute = false;
                cmd.Start();

                cmd.StandardInput.WriteLine("echo Oscar");
                cmd.StandardInput.Flush();
                cmd.StandardInput.Close();
                cmd.WaitForExit();
                Console.WriteLine(cmd.StandardOutput.ReadToEnd());

            }
            catch (Exception ex)
            {
                // Implement appropriate error handling here.
                Console.WriteLine("errore:" + ex.Message, "Errore sincronizzazione");
            }
        }
        public CMD(string command)
        {
            var proc1 = new ProcessStartInfo();
            proc1.UseShellExecute = true;

            proc1.WorkingDirectory = @"C:\Windows\System32";

            proc1.FileName = @"C:\Windows\System32\cmd.exe";
            proc1.Verb = "runas";
            proc1.Arguments = "/c " + command;
            proc1.WindowStyle = ProcessWindowStyle.Hidden;
            Process.Start(proc1);
        }
        public void CMD1()
        {
            var proc = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = @"C:\Program Files\Microsoft Visual Studio 14.0\Common7\IDE\tf.exe",
                    Arguments = "checkout AndroidManifest.xml",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true,
                    WorkingDirectory = @"C:\MyAndroidApp\"
                }
            };

            proc.Start();
        }
        private void CombineFiles(string jpgFileName, string zipFileName)
        {
            using (Stream original = new FileStream(jpgFileName, FileMode.Append))
            {
                using (Stream extra = new FileStream(zipFileName, FileMode.Open, FileAccess.Read))
                {
                    var buffer = new byte[32 * 1024];

                    int blockSize;
                    while ((blockSize = extra.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        original.Write(buffer, 0, blockSize);
                    }
                }
            }
        }
    }

}
