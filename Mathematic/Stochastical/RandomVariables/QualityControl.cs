using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Mathematic.Stochastical.RandomVariables
{
    class QualityControl
    {
    }
    /*
    class ExportClass
    {
        //以下两个函数是关于导出EXCEL表格的，是通过网上直接找到使用的，尚未理解。
        public void ExportToExecl(ListView listView)     //导出excel
        {
            System.Windows.Forms.SaveFileDialog sfd = new SaveFileDialog();
            sfd.DefaultExt = "xls";
            sfd.Filter = "Excel文件(*.xls)|*.xls";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                DoExport(listView, sfd.FileName);
            }
        }

        private void DoExport(ListView listView, string strFileName)
        {
            int rowNum = listView.Items.Count;
            int columnNum = listView.Items[0].SubItems.Count;
            int rowIndex = 1;
            int columnIndex = 0;
            if (rowNum == 0 || string.IsNullOrEmpty(strFileName))
            {
                return;
            }
            if (rowNum > 0)
            {
                Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application();
                if (xlApp == null)
                {
                    MessageBox.Show("无法创建excel对象，可能您的系统没有安装excel");
                    return;
                }
                xlApp.DefaultFilePath = "";
                xlApp.DisplayAlerts = true;
                xlApp.SheetsInNewWorkbook = 1;
                Microsoft.Office.Interop.Excel.Workbook xlBook = xlApp.Workbooks.Add(true);
                //将ListView的列名导入Excel表第一行
                foreach (ColumnHeader dc in listView.Columns)
                {
                    columnIndex++;
                    xlApp.Cells[rowIndex, columnIndex] = dc.Text;
                }
                //将ListView中的数据导入Excel中
                for (int i = 0; i < rowNum; i++)
                {
                    rowIndex++;
                    columnIndex = 0;
                    for (int j = 0; j < columnNum; j++)
                    {
                        columnIndex++;
                        //注意这个在导出的时候加了“\t” 的目的就是避免导出的数据显示为科学计数法。可以放在每行的首尾。
                        xlApp.Cells[rowIndex, columnIndex] = Convert.ToString(listView.Items[i].SubItems[j].Text) + "\t";
                    }
                }
                //例外需要说明的是用strFileName,Excel.XlFileFormat.xlExcel9795保存方式时 当你的Excel版本不是95、97 而是2003、2007 时导出的时候会报一个错误：异常来自 HRESULT:0x800A03EC。 解决办法就是换成strFileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal。
                xlBook.SaveAs(strFileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal, System.Type.Missing, System.Type.Missing, System.Type.Missing, System.Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, System.Type.Missing, System.Type.Missing, System.Type.Missing, System.Type.Missing, System.Type.Missing);
                xlApp = null;
                xlBook = null;
                MessageBox.Show("OK:测量数据导入到Excel成功！");
            }
        }
    }
    class ValueClass
    {
        public float[] xarr;       //传入的样本数据数组
        public float xmax = 0;     //数组中的最大值
        public float xmin = 0;     //数组中的最小值
        public float diff = 0;     //最大值与最小值的差
        public int group = 0;      //样本数据分组数
        public float[] limitnum;       //限制界限,比数组数量大1
        public float h = 0;      //组距
        public float simplex = 0;      //频数最大的组的中心值
        //public float cenplex = 0;       //最大频率
        public float[] cennum;     //中心值数组，和数组数量相同
        public int[] fnum;     //频数数组，和数组数量相同
        public float[] unum;       //简化中心值，和数组数量相同
        public float xave = 0;     //样本数据平均数
        public float snum;     //标准偏差
        public float xx = 0;        //简化公式所求样本平均值
        public float xs = 0;        //简化公式所求样本标准偏差

        CommonClass commonclass = new CommonClass();

        public ValueClass(float[] xvalue, int xgroup = 10)       //带两个参数的构造函数，第一个参数是样本数据数组，第二个参数是分组数
        {
            group = xgroup;
            xarr = new float[xvalue.Count()];
            xarr = xvalue;
            reorderValue();
            xMaxMin();
            hValue();
            limitNum();
            cenNum();
            fNum();
            uNum();
            xAverage();
            xX();
            sNum();
            xS();
        }

        private void reorderValue()        //将数组内的数字由大到小排序,并求出最大最小值的差
        {
            float[] result = commonclass.maxTomin(xarr);
            xmax = Convert.ToSingle(result[0]);
            xmin = Convert.ToSingle(result[result.Count() - 1]);
        }

        private void xMaxMin()        //求得X的最大值与最小值的差
        {
            diff = xmax - xmin;
        }

        public void hValue()     //获取组距h的值,组距为整数
        {
            //int x = Convert.ToInt32(diff) % Convert.ToInt32(group);
            //if (x != 0)
            //{
            //    h = Convert.ToInt32(diff / group);
            //}
            //else
            //{
            //    h = Convert.ToInt32(diff / group);
            //}
            h = diff / group;
        }

        private void limitNum()     //求得各组限制界限的函数
        {
            limitnum = new float[group + 1];
            limitnum[0] = xmin - (h / 2);
            for (int i = 1; i < group + 1; i++)
            {
                limitnum[i] = limitnum[i - 1] + h;
            }
        }

        private void cenNum()       //求得中心值的函数
        {
            cennum = new float[group];
            for (int i = 0; i < group; i++)
            {
                cennum[i] = (limitnum[i + 1] + limitnum[i]) / 2;
            }
        }

        private void fNum()     //求得每组频数的函数
        {
            fnum = new int[group];
            int o = 0;      //第o组频数
            xarr = commonclass.minTomax(xarr);
            for (int i = 0; i < xarr.Count(); i++)
            {
                if (xarr[i] <= limitnum[o + 1])
                {
                    fnum[o]++;
                }
                else
                {
                    if (o >= group - 1)
                    {
                        fnum[group - 1]++;
                    }
                    else
                    {
                        o++;
                        fnum[o]++;
                    }
                }
            }
        }

        private void uNum()     //求得每组的简化中心值函数
        {
            int o = 0;      //

            for (int i = 1; i < group; i++)
            {
                if (fnum[o] >= fnum[i])
                {

                }
                else
                {
                    o = i;
                }
            }
            simplex = cennum[o];
            unum = new float[group];
            for (int i = 0; i < group; i++)
            {
                unum[i] = (cennum[i] - simplex) / h;
            }
        }

        private void xAverage()       //求一组数据的平均数
        {
            for (int i = 0; i < xarr.Count(); i++)
            {

                xave += xarr[i];
            }
            xave /= xarr.Count();
        }

        private void xX()       //通过简化公式求样本平均值的函数
        {
            float suma = 0;
            float sumb = 0;
            for (int i = 0; i < group; i++)
            {
                suma += (fnum[i] * unum[i]);
                sumb += fnum[i];
            }
            xx = simplex + h * (suma / sumb);
        }

        private void sNum()     //通过标准公式求标准偏差的函数
        {
            double sumxx = 0;
            for (int i = 0; i < xarr.Count(); i++)
            {
                sumxx += Math.Pow(xarr[i] - xave, 2);
            }
            snum = Convert.ToSingle(Math.Sqrt(sumxx / xarr.Count()));
        }

        private void xS()       //通过简化公式求标准偏差的函数
        {
            double suma = 0;
            float sumb = 0;
            float sumc = 0;
            for (int i = 0; i < group; i++)
            {
                suma += (fnum[i] * Math.Pow(unum[i], 2));
                sumb += (fnum[i] * unum[i]);
                sumc += fnum[i];
            }
            xs = Convert.ToSingle(h * Math.Sqrt((suma / sumc) - Math.Pow((sumb / sumc), 2)));
        }

    }
    class StateClass
    {
        SQL_Class SQLClass = new SQL_Class();

        public int state;

        public void UpdateProcess(int measure_id, float measure, string ucl, string lcl)
        {
            if (ucl == "" && lcl == "")
            {
                state = 3;
            }
            else if (ucl == "")
            {
                float process_lcl = Convert.ToSingle(lcl);
                if (measure >= process_lcl)
                {
                    state = 3;
                }
                else
                {
                    state = 0;
                }
            }
            else if (lcl == "")
            {
                float process_ucl = Convert.ToSingle(ucl);
                if (measure <= process_ucl)
                {
                    state = 3;
                }
                else
                {
                    state = 0;
                }
            }
            else
            {
                float process_ucl = Convert.ToSingle(ucl);
                float process_lcl = Convert.ToSingle(lcl);
                if (measure >= process_lcl && measure <= process_ucl)
                {
                    state = 3;
                }
                else
                {
                    state = 0;
                }
            }

            SQLClass.getsqlcom("update measure set measure_state = '" + state + "' where measure_id = '" + measure_id + "'");

        }

        public int UpdateMeasure(float measure, int process_id)
        {
            DataSet DSet = SQLClass.getDataSet("select process_ucl,process_lcl from process where process_id = '" + process_id + "'", "数据库信息表");
            DataTable dt = DSet.Tables["数据库信息表"];        //创建一个DataTable对象

            if (dt.Rows.Count > 0)
            {
                string ucl = dt.Rows[0][0].ToString();
                string lcl = dt.Rows[0][1].ToString();

                if (ucl == "absoluteness" && lcl == "absoluteness")
                {
                    state = 3;
                }
                else if (ucl == "absoluteness")
                {
                    float process_lcl = Convert.ToSingle(lcl);
                    if (measure >= process_lcl)
                    {
                        state = 3;
                    }
                    else
                    {
                        state = 0;
                    }
                }
                else if (lcl == "absoluteness")
                {
                    float process_ucl = Convert.ToSingle(ucl);
                    if (measure <= process_ucl)
                    {
                        state = 3;
                    }
                    else
                    {
                        state = 0;
                    }
                }
                else
                {
                    float process_ucl = Convert.ToSingle(ucl);
                    float process_lcl = Convert.ToSingle(lcl);
                    if (measure >= process_lcl && measure <= process_ucl)
                    {
                        state = 3;
                    }
                    else
                    {
                        state = 0;
                    }
                }

            }
            else
            {

            }

            return state;
        }
    }
    class StandardClass
    {
        public string[] CpkStandard(float cpk)
        {
            string[] returncpk = { "级别", "工序能力指数", "对应关系", "不合格品率", "工序能力分析" };
            float[,] cpkstandard = { { 1.67F, 10, 0.0000006F }, { 1.33F, 8, 0.00006F }, { 1F, 6, 0.0027F }, { 0.67F, 4, 0.0445F } };
            if (cpk > 1.67)
            {
                returncpk[0] = "特级";
                returncpk[1] = "Cpk > 1.67";
                returncpk[2] = "P < 0.000 06%";
                returncpk[3] = "工序能力很充分";
            }
            else if (cpk > 1.33 && cpk <= 1.67)
            {
                returncpk[0] = "一级";
                returncpk[1] = "1.33 < Cpk <= 1.67";
                returncpk[2] = "0.000 06% < P <= 0.006%";
                returncpk[3] = "工序能力充分";
            }
            else if (cpk > 1 && cpk <= 1.33)
            {
                returncpk[0] = "二级";
                returncpk[1] = "1 < Cpk <= 1.33";
                returncpk[2] = "0.006% < P <= 0.27%";
                returncpk[3] = "工序能力尚可";
            }
            else if (cpk > 0.67 && cpk <= 1)
            {
                returncpk[0] = "三级";
                returncpk[1] = "0.67 < Cpk <= 1";
                returncpk[2] = "0.27% < P <= 4.45%";
                returncpk[3] = "工序能力不足";
            }
            else
            {
                returncpk[0] = "四级";
                returncpk[1] = "Cpk <= 0.67";
                returncpk[2] = "P > 4.45%";
                returncpk[3] = "工序能力严重不足";
            }
            return returncpk;
        }

        public float[] controlParameter(int n)
        {
            float[] returnparameter = new float[10];
            switch (n)
            {
                case 2:
                    returnparameter[0] = 1.880F;        //A2
                    returnparameter[1] = 2.224F;        //A3
                    returnparameter[2] = 1.000F;        //m3
                    returnparameter[3] = 1.880F;        //m3A2
                    returnparameter[4] = 1.128F;        //d2
                    returnparameter[5] = 0.853F;        //d3
                    returnparameter[6] = 3.686F;        //D2
                    //returnparameter[7] = ;        //D3
                    returnparameter[8] = 3.267F;        //D4
                    returnparameter[9] = 2.660F;        //E2
                    break;
                case 3:
                    returnparameter[0] = 1.023F;
                    returnparameter[1] = 1.099F;
                    returnparameter[2] = 1.160F;
                    returnparameter[3] = 1.187F;
                    returnparameter[4] = 1.693F;
                    returnparameter[5] = 0.888F;
                    returnparameter[6] = 4.358F;
                    //returnparameter[7] = ;
                    returnparameter[8] = 2.575F;
                    returnparameter[9] = 1.772F;
                    break;
                case 4:
                    returnparameter[0] = 0.729F;
                    returnparameter[1] = 0.758F;
                    returnparameter[2] = 1.092F;
                    returnparameter[3] = 0.796F;
                    returnparameter[4] = 2.059F;
                    returnparameter[5] = 0.880F;
                    returnparameter[6] = 4.698F;
                    //returnparameter[7] = ;
                    returnparameter[8] = 2.282F;
                    returnparameter[9] = 1.457F;
                    break;
                case 5:
                    returnparameter[0] = 0.577F;
                    returnparameter[1] = 0.594F;
                    returnparameter[2] = 1.198F;
                    returnparameter[3] = 0.691F;
                    returnparameter[4] = 9.326F;
                    returnparameter[5] = 0.864F;
                    returnparameter[6] = 4.918F;
                    //returnparameter[7] = ;
                    returnparameter[8] = 2.115F;
                    returnparameter[9] = 1.290F;
                    break;
                case 6:
                    returnparameter[0] = 0.483F;
                    returnparameter[1] = 0.495F;
                    returnparameter[2] = 1.135F;
                    returnparameter[3] = 0.549F;
                    returnparameter[4] = 2.534F;
                    returnparameter[5] = 0.848F;
                    returnparameter[6] = 5.078F;
                    //returnparameter[7] = ;
                    returnparameter[8] = 2.004F;
                    returnparameter[9] = 1.184F;
                    break;
                case 7:
                    returnparameter[0] = 0.419F;
                    returnparameter[1] = 0.429F;
                    returnparameter[2] = 1.214F;
                    returnparameter[3] = 0.509F;
                    returnparameter[4] = 2.704F;
                    returnparameter[5] = 0.833F;
                    returnparameter[6] = 5.203F;
                    returnparameter[7] = 0.076F;
                    returnparameter[8] = 1.924F;
                    returnparameter[9] = 1.109F;
                    break;
                case 8:
                    returnparameter[0] = 0.373F;
                    returnparameter[1] = 0.380F;
                    returnparameter[2] = 1.166F;
                    returnparameter[3] = 0.432F;
                    returnparameter[4] = 2.847F;
                    returnparameter[5] = 0.820F;
                    returnparameter[6] = 5.307F;
                    returnparameter[7] = 0.136F;
                    returnparameter[8] = 1.864F;
                    returnparameter[9] = 1.054F;
                    break;
                case 9:
                    returnparameter[0] = 0.337F;
                    returnparameter[1] = 0.343F;
                    returnparameter[2] = 1.223F;
                    returnparameter[3] = 0.412F;
                    returnparameter[4] = 2.970F;
                    returnparameter[5] = 0.808F;
                    returnparameter[6] = 5.394F;
                    returnparameter[7] = 0.184F;
                    returnparameter[8] = 1.816F;
                    returnparameter[9] = 1.010F;
                    break;
                case 10:
                    returnparameter[0] = 0.308F;
                    returnparameter[1] = 0.314F;
                    returnparameter[2] = 1.177F;
                    returnparameter[3] = 0.363F;
                    returnparameter[4] = 3.173F;
                    returnparameter[5] = 0.797F;
                    returnparameter[6] = 5.469F;
                    returnparameter[7] = 0.223F;
                    returnparameter[8] = 1.777F;
                    returnparameter[9] = 0.975F;
                    break;
            }

            return returnparameter;
        }
    }
    class CommonClass
    {
    
         // xSorting(float[])    输入一个浮点型数组，返回数组中的最大值[0]、中值[1]、最小值[2]
         // maxTomin(float[])    输入一个浮点型数组，返回由大到小排列的新数组
         // Dvalue(float[])      输入一个浮点型数组，返回数组中最大最小值的差，即极差
         // xBar(float[])        输入一个浮点型数组，返回数组的平均值
         // sDeviation(float[])  输入一个浮点型数组，返回数组的标准偏差
         

        public float[] xSorting(float[] tempxarr)       //排序
        {
            float[] xsorting = new float[3];
            tempxarr = maxTomin(tempxarr);
            xsorting[2] = tempxarr[tempxarr.Count() - 1];
            if ((tempxarr.Count() % 2) == 0)
            {
                xsorting[1] = (tempxarr[(tempxarr.Count() / 2)] + tempxarr[(tempxarr.Count() / 2) - 1]) / 2;
            }
            else
            {
                xsorting[1] = tempxarr[(tempxarr.Count() / 2)];
            }
            xsorting[0] = tempxarr[0];
            return xsorting;
        }

        public float[] minTomax(float[] temptempxarr)
        {
            for (int i = 1; i < temptempxarr.Count(); i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (temptempxarr[i] >= temptempxarr[j])
                    {

                    }
                    else if (temptempxarr[i] < temptempxarr[j])
                    {
                        float tempxvalue;
                        tempxvalue = temptempxarr[i];
                        temptempxarr[i] = temptempxarr[j];
                        temptempxarr[j] = tempxvalue;
                    }
                }
            }
            return temptempxarr;
        }

        public float[] maxTomin(float[] temptempxarr)
        {
            for (int i = 1; i < temptempxarr.Count(); i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (temptempxarr[i] >= temptempxarr[j])
                    {
                        float tempxvalue;
                        tempxvalue = temptempxarr[i];
                        temptempxarr[i] = temptempxarr[j];
                        temptempxarr[j] = tempxvalue;
                    }
                    else if (temptempxarr[i] < temptempxarr[j])
                    {

                    }
                }
            }
            return temptempxarr;
        }

        public int[] minTomax(int[] temptempxarr)
        {
            for (int i = 1; i < temptempxarr.Count(); i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (temptempxarr[i] >= temptempxarr[j])
                    {

                    }
                    else if (temptempxarr[i] < temptempxarr[j])
                    {
                        int tempxvalue;
                        tempxvalue = temptempxarr[i];
                        temptempxarr[i] = temptempxarr[j];
                        temptempxarr[j] = tempxvalue;
                    }
                }
            }
            return temptempxarr;
        }

        public int[] maxTomin(int[] temptempxarr)
        {
            for (int i = 1; i < temptempxarr.Count(); i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (temptempxarr[i] >= temptempxarr[j])
                    {
                        int tempxvalue;
                        tempxvalue = temptempxarr[i];
                        temptempxarr[i] = temptempxarr[j];
                        temptempxarr[j] = tempxvalue;
                    }
                    else if (temptempxarr[i] < temptempxarr[j])
                    {

                    }
                }
            }
            return temptempxarr;
        }

        public float Dvalue(float[] tempxarr)       //求极差
        {
            float[] xsorting = xSorting(tempxarr);
            return (xsorting[2] - xsorting[0]);
        }

        public float xBar(float[] tempxarr)     //标准公式求平均值
        {
            float xbar = 0;
            for (int i = 0; i < tempxarr.Count(); i++)
            {

                xbar = xbar + tempxarr[i];
            }
            return (xbar / tempxarr.Count());
        }

        public float sDeviation(float[] tempxarr)     //通过标准公式求标准偏差的函数
        {
            double sumxx = 0;
            float xbar = xBar(tempxarr);
            for (int i = 0; i < tempxarr.Count(); i++)
            {
                sumxx += Math.Pow((tempxarr[i] - xbar), 2);
            }
            float s = Convert.ToSingle(Math.Sqrt(sumxx / tempxarr.Count()));
            return s;
        }
    }
    class ChartClass
    {
        public float xbar = 0;      //X数据的平均数
        public float xbarbar = 0;       //X分组平均数的平均数
        public float xmedianbar = 0;        //X的中位值平均数
        public float xmax = 0;
        public float xmin = 0;
        public float rmax = 0;
        public float rmin = 0;
        public float r = 0;     //极差平均值
        public float svalue = 0;        //标准偏差
        public float xcl = 0;       //X中线
        public float xucl = 0;      //X控制图上限
        public float xlcl = 0;      //X控制图下限
        public float rcl = 0;       //R控制图中线
        public float rucl = 0;      //R控制图上限
        public float rlcl = 0;      //R控制图下限
        public float[] xarr;      //X数组
        public string[] rtemp;       //
        public float[] rlist;       //各组极差R列表
        public string[] xtemp;    //
        public float[] xlist;       //各组平均值Xbar列表
        public int n;       //分组数量
        public string charttype;        //控制图类型

        public ChartClass(float[] x, string type, int nnum = 2)
        {
            n = nnum;       //定义数组
            charttype = type;       //定义类型
            xarr = new float[x.Count()];       //确定数组大小
            for (int i = 0; i < x.Count(); i++)     //循环
            {
                xarr[i] = x[i];     //赋值新数组
            }
            ControlLine();
        }

        private void ControlLine()
        {
            float[] parameter = new float[10];      //定义参数数组，用于获取参数表
            StandardClass standardclass = new StandardClass();      //新建一个标准数据获取类
            parameter = standardclass.controlParameter(n);      //获取标准参数值

            switch (charttype)      //判断类型并执行相应程序
            {
                case "X":       //当类型为X时执行
                    //确定数组大小，数组大小与传入的样本数量相同
                    xlist = new float[xarr.Count()];
                    rlist = new float[xarr.Count()];

                    xtemp = new string[xarr.Count()];
                    rtemp = new string[xarr.Count()];

                    for (int i = 0; i < xarr.Count(); i++)      //循环求得所有样本X的和
                    {
                        xlist[i] = xarr[i];
                        xtemp[i] = xarr[i].ToString();
                    }
                    xbar = xAve(xlist);       //样本X的总和除以样本个数，求出平均值Xbar

                    double sumxx = 0;       //定义一个双精度变量
                    for (int i = 0; i < xarr.Count(); i++)      //循环，并求出标准偏差
                    {
                        sumxx += Math.Pow((Convert.ToSingle(xarr[i]) - Convert.ToSingle(xbar)), 2);
                    }
                    svalue = Convert.ToSingle(Math.Sqrt(sumxx / xarr.Count()));     //求得标准偏差

                    //计算出控制界限
                    xcl = xbar;
                    xucl = xbar + (3 * svalue);
                    xlcl = xbar - (3 * svalue);
                    break;
                case "Xbar-R":      //当类型为Xbar-R时执行
                    //确定数组大小，数组大小为传入样本数量除以每个样本组包含的样本数
                    xlist = new float[xarr.Count() / n];
                    rlist = new float[xarr.Count() / n];

                    xtemp = new string[xarr.Count() / n];
                    rtemp = new string[xarr.Count() / n];

                    for (int i = 0; i < xarr.Count() / n; i++)      //循环，次数为样本组数
                    {
                        float[] tempxarr = new float[n];       //定义一个临时变量，用以储存单个样本组，为之后计算提供便利，数组大小为样本组样本数量
                        for (int j = 0; j < n; j++)      //循环，次数为样本组样本数量
                        {
                            tempxarr[j] = xarr[i * n + j];     //获取样本数据，注意下标，很关键。
                        }
                        xlist[i] = xAve(tempxarr);      //获取第i样本组平均值
                        xtemp[i] = xlist[i].ToString();
                        rlist[i] = dValue(tempxarr);        //获取第i样本组极差
                        rtemp[i] = rlist[i].ToString();
                    }
                    xbarbar = xAve(xlist);      //个样本组平均值的平均值
                    r = xAve(rlist);        //各样本组极差的平均值

                    //计算出控制上下限
                    xcl = xbarbar;
                    xucl = xbarbar + parameter[0] * r;
                    xlcl = xbarbar - parameter[0] * r;
                    rcl = r;
                    rucl = parameter[8] * r;
                    rlcl = parameter[7] * r;
                    break;
                case "Xmedian-R":       //当类型为Xmedian-R时执行
                    //确定数组大小，数组大小为传入样本数量除以每个样本组包含的样本数
                    xlist = new float[xarr.Count() / n];
                    rlist = new float[xarr.Count() / n];

                    xtemp = new string[xarr.Count() / n];
                    rtemp = new string[xarr.Count() / n];

                    //获取各个样本组的中位值和极差
                    for (int i = 0; i < xarr.Count() / n; i++)
                    {
                        float[] tempxarr = new float[n];
                        for (int j = 0; j < n; j++)
                        {
                            tempxarr[j] = xarr[i * n + j];     //获取样本数据，注意下标，很关键。
                        }
                        xlist[i] = xMid(tempxarr);      //获取第i样本组中位值
                        xtemp[i] = xlist[i].ToString();
                        rlist[i] = dValue(tempxarr);        //获取第i样本组极差
                        rtemp[i] = rlist[i].ToString();
                    }
                    xmedianbar = xAve(xlist);      //个样本组平均值的平均值
                    r = xAve(rlist);        //各样本组极差的平均值

                    //计算出控制上下限
                    xcl = xmedianbar;
                    xucl = xmedianbar + parameter[3] * r;
                    xlcl = xmedianbar - parameter[3] * r;
                    rcl = r;
                    rucl = parameter[8] * r;
                    rlcl = parameter[7] * r;
                    break;
                case "X-Rs":        //当类型为X-Rs时执行
                    n = 2;      //定义样本组数量，此处固定为2
                    xlist = new float[xarr.Count()];        //确定数组大小，数组大小为传入样本数量
                    rlist = new float[xarr.Count() - 1];        ////确定数组大小，数组大小为传入样本数量减一

                    xtemp = new string[xarr.Count()];
                    rtemp = new string[xarr.Count() - 1];

                    //默认2个样本为一组，极差数比总样本数少一
                    for (int i = 0; i < (xarr.Count() - 1); i++)        //设置下标-1是由于循环中会优先使用当前上标+1的数据，为了防止错误，此处使用了总样本数据量-1，循环结束后再补上未添加的数据
                    {
                        xlist[i] = xarr[i];
                        xtemp[i] = xarr[i].ToString();
                        rlist[i] = Math.Abs(xarr[i] - xarr[i + 1]);
                        rtemp[i] = rlist[i].ToString();
                    }

                    //此处是由于上部分循环还遗漏了最后一个X样本数据没有加入而再次补充
                    xlist[(xarr.Count() - 1)] = xarr[(xarr.Count() - 1)];       //补上xlist未添加的最后一个X的值
                    xtemp[(xarr.Count() - 1)] = xarr[(xarr.Count() - 1)].ToString();

                    xbar = xAve(xlist);
                    r = xAve(rlist);
                    parameter = standardclass.controlParameter(n);
                    xcl = xbar;
                    xucl = xbar + parameter[9] * r;
                    xlcl = xbar - parameter[9] * r;
                    rcl = r;
                    rucl = parameter[8] * r;
                    rlcl = parameter[7] * r;
                    break;
            }
            setMM();

            for (int i = 0; i < xlist.Count(); i++)
            {
                xlist[i] = Convert.ToSingle(xtemp[i]);
            }

            for (int i = 0; i < rlist.Count(); i++)
            {
                rlist[i] = Convert.ToSingle(rtemp[i]);
            }

        }

        public float xAve(float[] tempx)     //求平均数函数
        {
            float tempxbar = 0;
            for (int i = 0; i < tempx.Count(); i++)      //循环求得所有样本X的和
            {
                tempxbar += tempx[i];
            }
            return tempxbar /= tempx.Count();       //样本X的总和除以样本个数，求出平均值Xbar
        }

        public void sDev(float[] tempx)      //求标准差函数
        {

        }

        public float dValue(float[] tempx)        //求极差函数
        {
            tempx = maxTomin(tempx);        //将数组进行有大到小的排序
            return (tempx[0] - tempx[tempx.Count() - 1]);       //返回极差
        }

        public float[] maxTomin(float[] tempx)      //数组由达到小的排序
        {
            for (int i = 1; i < tempx.Count(); i++)
            {

                for (int j = 0; j < i; j++)
                {
                    if (tempx[j] < tempx[i])
                    {
                        float tempxvalue;
                        tempxvalue = tempx[i];
                        tempx[i] = tempx[j];
                        tempx[j] = tempxvalue;
                    }
                    else
                    {

                    }
                }
            }
            return tempx;
        }

        public float xMid(float[] tempx)       //获取中位值
        {
            tempx = maxTomin(tempx);
            //如果样本数为偶数，则取中间两个样本数据之和的平均值，否则直接取中位值
            if ((n % 2) == 0)
            {
                return ((tempx[(n / 2)] + tempx[((n / 2) - 1)]) / 2);       //注意下标
            }
            else
            {
                return tempx[((n / 2) - 1)];
            }
        }

        public void setMM()     //获取最大值和最小值
        {
            float[] tempx = maxTomin(xlist);
            float[] tempr = maxTomin(rlist);

            xmax = tempx[0];
            xmin = tempx[tempx.Count() - 1];
            rmax = tempr[0];
            rmin = tempr[tempr.Count() - 1];
        }

    }
    class CpkClass
    {
        public float Xbar;		//平均值，由外部传入
        public float Svalue;		//标准偏差值，由外部传入
        public float Tucl;		//上控制界限
        public float Tlcl;		//下控制界限
        public float Cp;		//过程能力指数
        public float Cpk;		//修正过程能力指数 最终使用的数据
        public float Tvalue;		//上下控制界限差
        public float Mvalue;		//中心值
        public float Kvalue;		//修正系数
        public bool is_ok;		//是否成功求得过程能力指数

        public CpkClass(float xave, float snum, string ucl, string lcl)
        {
            Xbar = xave;
            Svalue = snum;
            if ((ucl == "" || ucl == "absoluteness") && (lcl == "" || lcl == "absoluteness"))
            {
                is_ok = false;
            }
            else if (ucl == "" || ucl == "absoluteness")
            {
                if (lcl == "" || lcl == "absoluteness")
                {
                    is_ok = false;
                }
                else
                {
                    Tlcl = Convert.ToSingle(lcl);
                    SingleLcl();
                    is_ok = true;
                }
            }
            else if (lcl == "" || lcl == "absoluteness")
            {
                if (ucl == "" || ucl == "absoluteness")
                {
                    is_ok = false;
                }
                else
                {
                    Tucl = Convert.ToSingle(ucl);
                    SingleUcl();
                    is_ok = true;
                }
            }
            else
            {
                Tucl = Convert.ToSingle(ucl);
                Tlcl = Convert.ToSingle(lcl);
                Doublecl();
                is_ok = true;
            }
        }

        private void SingleUcl()
        {
            if (Convert.ToString(Math.Abs(Tucl - Xbar)) == (Tucl - Xbar).ToString())
            {
                Cpk = (Tucl - Xbar) / (3 * Svalue);
            }
            else
            {
                Cpk = 0;
            }

        }

        private void SingleLcl()
        {
            if (Convert.ToString(Math.Abs(Xbar - Tlcl)) == (Xbar - Tlcl).ToString())
            {
                Cpk = (Xbar - Tlcl) / (3 * Svalue);
            }
            else
            {
                Cpk = 0;
            }
        }

        private void Doublecl()
        {
            Mvalue = (Tucl + Tlcl) / 2;
            Tvalue = Tucl - Tlcl;
            Kvalue = Math.Abs(Mvalue - Xbar) / (Tvalue / 2);
            Cp = Tvalue / (6 * Svalue);
            Cpk = Cp * (1 - Kvalue);
        }
    }*/
}
