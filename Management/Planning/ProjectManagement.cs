using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Management
{ 
    public class ProjectManagement
    {
        struct Milestones
        {
            string MilestoneTitle;
            string TargetCompletationData;
            string ActualData;
        }
        class Opening
        {
            class BrainStorming { } 
            class ProjectCharter
            {
                string ProjectTitle;
                string ProjectManager;
                string ProjectSponsor;

                string DateStart;
                string DateFinish;

                #region Business Need
                string ProjectScope;
                string[] Deliverables;
                string[] RisksAndIssues;
                string[] AssumptionsDependencies;
                #endregion

                #region Milestones Schedulation
                List<Milestones> Milestones;
                #endregion

                #region Project Team

                #endregion
            }
        }
        class Planning
        {
            #region Baseline Scope
            Dictionary<string, string> DeliverableRequiremtens;
            List<Milestones> Milestones;
            List<string> Limitless;
            #endregion

            #region Work Breakdown Sturcture
            BreakdownStructure WorkBS = new BreakdownStructure();
            #endregion

            #region Organization Project
            BreakdownStructure Organigram = new BreakdownStructure();
            BreakdownStructure OrganizationBS = new BreakdownStructure();
            class ResponsibilityAssignmentMatrix
            {
                BreakdownStructure WorkBS = new BreakdownStructure();
                BreakdownStructure OrganizationBS = new BreakdownStructure();
                Matrix matrix = new Matrix();
            }
            #endregion

            #region Estimation Resource and Time
            BreakdownStructure CostBS = new BreakdownStructure();
            #endregion

            #region Schedulation Project
            class Gantt
            {
                string WorkPackage;
                int PlanningTime;
                string Previous;
            }
            class ReticularTecnique : Gantt
            {
                Matrix MarkovChainWP;
                int EarlyStart;
                int EarlyFinish;
                int LateStart;
                int lateFinish;
                int TotalFloat;
                int FreeFloat;
            }
            #endregion

            #region Estimation Costs & Budgeting
            void NormalCost(double[] WPFromReport, string type)
            {
                switch (type)
                {
                    case "Planned": break;
                    case "Minimum": break;
                    case "Ideal": break;
                }

            }
            struct QualitativeAnalysis
            {
                string WP;
                int ActivityElementsCount;
                int ActivitiesComplexity;
                double IncidenceActivityElements;
                double IncidenceActivitiesComplexity;
            }
            void ApproachTopDown(BreakdownStructure wbs, )
            {
                
            }
            void ApproachBottomUp(BreakdownStructure wbs, double budgetingInitial)
            {

            }
            #endregion

            #region Risk Managment

            #region Identify
            #endregion
            #region Analysis
            #endregion
            #region RiskPlanning
            #endregion
            #region Monitoring&Control
            #endregion

            #endregion

        }
        class Execution
        {

        }
        class Monitoring
        {

        }
        class Control
        {
            //Some index to calculate
            //CV
            //SV
            //CPI
            //SPI

            //
        }
        class Closing
        {
            #region Report
            //Reportage using Excel with uniform style
            #endregion
        }
    }
 
}
