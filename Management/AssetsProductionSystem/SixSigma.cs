using IntelligencBusiness.Management.ProjectManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligencBusiness.Management
{

    class SixSigma
    {
        class Organization
        {
            class MasterBlackBelt
            {
                string name;
                BlackBelt[] blackBelts = new BlackBelt[10];
                class BlackBelt
                {
                    string name;
                    GreenBelt[] blackBelts = new GreenBelt[6];
                    class GreenBelt//ProjectManager
                    {
                        string name;
                    }
                }
            }

        }
        class DMAIC
        {
            class Define
            {
                //Analysis current baseline
                //Business Case
                //Goal statemet
                //Stakeholder map
                //Risk Analysis
                //Time resource plan
                //Team Charter
                //Project Charter
                class ProjectCharter
                {
                    string ProjectName;
                    string Sponsor;
                    string MasterBlackBelt;
                    string BlackBelt;
                    string GreenBelt;

                    string DateStart;
                    string DateFinish;

                    #region Project Description
                    string Scope;
                    string[] Goals;
                    string[] DesideredResults;
                    string[] RequestedSupport;
                    string[] CustomersBenefits;

                    #endregion

                    #region Schedulation Phases
                    #endregion
                }
                class SIPOC
                {
                    //Acronymous
                    string[] Suppliers;
                    string[] Inputs;
                    string[] Process;
                    string[] Outputs;
                    string[] Control;

                    //Relation
                    string[][] SI;
                    string[][] IP;
                    string[][] PO;
                    string[][] OC;

                }
                
                class VoiceOfCustomer
                {
                    class CriticalToQuality
                    {
                        //list of customers's necesseties
                        List<string> necessities = new List<string>();
                        //"trainante" elements
                        BreakdownStructure CTQ;
                        //"dettaglaite in piu livelli con opportuni criteri"
                        //stop to necessary-sufficient layer
                        //Tree from necesseties of customers to struct into more layers until 
                    }
                }

            }
            class Measure
            {
                //characteristic of data and its type (sufficiente,rilevante,rappresentativo,concettuali)
                Dictionary<string, string> charachetistic_data;
                //indentify fundamental measurement (Input:CTQ output:Matrix Priority qualitativly)
                //struct data (fuzzy logic CHI COSA DOVE QUANDO)
                //sampling (type data, goal, target, confidency level
                double estimationvaluemedium(float s, float d) => Math.Sqrt((s + s) / d);
                double estimationproportion(float s, float d, float p) => Math.Sqrt(2 / d) * p * (1 - p);
                double estimationfinite(float n, float N) => n / (1 + n / N);
                //validation sistem measurment Gage R&R
                //Tree:
                //1.Variazione totale
                //1.1 Variazione part to part
                //1.2 Variazione sistema misura
                //1.2.1 dovuta al Gage
                //1.2.2 dovuta agli operatori
                //%R&R
                double RER(float s_measure, float s_tot) => s_measure / s_tot;
                //%P&T
                double PET(float s_measure, float tollerance) => 5.15 * s_measure / tollerance;
                double NumeberDistinct(float s_parttopart, float s_measure) => 1.41 * s_parttopart / s_measure;
                bool IsMinOf(float numb, float limit) => numb < limit ? true : false;

            }
            class Analyse
            {
                //Dispersion Diagram                            OK
                //Ishikawa Diagram                              
                //verify hpotesies and regression analisys      
                //1.Test T, Test T a coppie, ANOVA              OK            
                //2.Regression                                  OK
                //3.Chi^2                                       OK
                //2.Logistic Regression                         OK
                //Progettazione degli Esperimenti   (Desgin of Experiment)

            }
            class Improve
            {
                //Chois DMAIC or DFSS


            }
            class Control
            {
                //Statistical Process Control
                //"carte di controllo"
            }

        }
        class DFSS
        {
            //variable attempted custoners
            //technology development
            //profit generation
            //sistem limit
            //process to relook
            //reduce time product realization, decelopmebt cost, 
        }
    }

}
