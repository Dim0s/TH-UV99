using System;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Threading;
using System.Timers;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000012 RID: 18
	public partial class TestModWin : Form
	{
		// Token: 0x060001DD RID: 477 RVA: 0x0002150C File Offset: 0x0001F70C
		public TestModWin()
		{
			string[,] array = new string[2, 20];
			array[0, 0] = "当前串口";
			array[0, 1] = "：被占用,请选择其它串口！";
			array[0, 2] = "逻辑出错步聚:";
			array[0, 3] = "通信失败";
			array[0, 4] = "通信超时，请检查串口选择是否正确!";
			array[0, 5] = "非0XFD结束符！";
			array[0, 6] = "非握手应答指应";
			array[0, 7] = "非波特率应答指令";
			array[0, 8] = "读写频密码不正确！";
			array[0, 9] = "非读写频应答指令！";
			array[0, 10] = "非读频应答指令！";
			array[0, 11] = "非写频应答指令！";
			array[0, 12] = "通信成功!";
			array[0, 13] = "非通讯结束应答指令";
			array[0, 14] = "数据非法异常！";
			array[0, 15] = "通信超时";
			array[0, 16] = "非法异常";
			array[0, 17] = "当前无可用端口";
			array[0, 18] = "默认文件禁止替换:";
			array[0, 19] = "SendComDatPro事件指令:";
			array[1, 0] = "Comport";
			array[1, 1] = "：Occupancy!";
			array[1, 2] = "Logic code Error:";
			array[1, 3] = "Connect Error";
			array[1, 4] = "Connect TimeOut,Please Check Comport!";
			array[1, 5] = "Connect Error";
			array[1, 6] = "Connect Error";
			array[1, 7] = "Connect Error";
			array[1, 8] = "Code Error！";
			array[1, 9] = "Connect Error！";
			array[1, 10] = "Connect Error！";
			array[1, 11] = "Connect Error！";
			array[1, 12] = "Succeed!";
			array[1, 13] = "Connect Error";
			array[1, 14] = "Connect Error！";
			array[1, 15] = "Connect Error";
			array[1, 16] = "Connect Error";
			array[1, 17] = "No Comm";
			array[1, 18] = "Defalt File\t!";
			array[1, 19] = "SendComDatPro Even:";
			this.MessBoxName = array;
			this.GbCommDelay = 15;
			array = new string[108, 6];
			array[0, 0] = "1";
			array[0, 1] = "TUNE 1";
			array[0, 2] = "255";
			array[0, 3] = "202";
			array[0, 4] = "134.025M";
			array[0, 5] = "NO";
			array[1, 0] = "2";
			array[1, 1] = "TUNE 2";
			array[1, 2] = "255";
			array[1, 3] = "202";
			array[1, 4] = "139.025M";
			array[1, 5] = "NO";
			array[2, 0] = "3";
			array[2, 1] = "TUNE 3";
			array[2, 2] = "255";
			array[2, 3] = "202";
			array[2, 4] = "144.025M";
			array[2, 5] = "NO";
			array[3, 0] = "4";
			array[3, 1] = "AM_Sql_1 1";
			array[3, 2] = "255";
			array[3, 3] = "202";
			array[3, 4] = "108.025M";
			array[3, 5] = "NO";
			array[4, 0] = "5";
			array[4, 1] = "AM_Sql_1 2";
			array[4, 2] = "255";
			array[4, 3] = "202";
			array[4, 4] = "122.025M";
			array[4, 5] = "NO";
			array[5, 0] = "6";
			array[5, 1] = "AM_Sql_1 3";
			array[5, 2] = "255";
			array[5, 3] = "202";
			array[5, 4] = "135.987M";
			array[5, 5] = "NO";
			array[6, 0] = "7";
			array[6, 1] = "AM_Sql_9 1";
			array[6, 2] = "255";
			array[6, 3] = "202";
			array[6, 4] = "108.025M";
			array[6, 5] = "NO";
			array[7, 0] = "8";
			array[7, 1] = "AM_Sql_9 2";
			array[7, 2] = "255";
			array[7, 3] = "202";
			array[7, 4] = "122.025M";
			array[7, 5] = "NO";
			array[8, 0] = "9";
			array[8, 1] = "AM_Sql_9 3";
			array[8, 2] = "255";
			array[8, 3] = "202";
			array[8, 4] = "135.987M";
			array[8, 5] = "NO";
			array[9, 0] = "10";
			array[9, 1] = "Sql_1 1";
			array[9, 2] = "255";
			array[9, 3] = "202";
			array[9, 4] = "134.025M";
			array[9, 5] = "NO";
			array[10, 0] = "11";
			array[10, 1] = "Sql_1 2";
			array[10, 2] = "255";
			array[10, 3] = "202";
			array[10, 4] = "154.025M";
			array[10, 5] = "NO";
			array[11, 0] = "12";
			array[11, 1] = "Sql_1 3";
			array[11, 2] = "255";
			array[11, 3] = "202";
			array[11, 4] = "173.9875M";
			array[11, 5] = "NO";
			array[12, 0] = "13";
			array[12, 1] = "Sql_9 1";
			array[12, 2] = "255";
			array[12, 3] = "202";
			array[12, 4] = "173.975M";
			array[12, 5] = "NO";
			array[13, 0] = "14";
			array[13, 1] = "Sql_9 2";
			array[13, 2] = "255";
			array[13, 3] = "202";
			array[13, 4] = "154.025M";
			array[13, 5] = "NO";
			array[14, 0] = "15";
			array[14, 1] = "Sql_9 3";
			array[14, 2] = "255";
			array[14, 3] = "202";
			array[14, 4] = "173.975M";
			array[14, 5] = "NO";
			array[15, 0] = "16";
			array[15, 1] = "RSSI_1";
			array[15, 2] = "255";
			array[15, 3] = "202";
			array[15, 4] = "154.025M";
			array[15, 5] = "是";
			array[16, 0] = "17";
			array[16, 1] = "RSSI_FULL";
			array[16, 2] = "255";
			array[16, 3] = "202";
			array[16, 4] = "154.025M";
			array[16, 5] = "是";
			array[17, 0] = "18";
			array[17, 1] = "LOW 1";
			array[17, 2] = "255";
			array[17, 3] = "202";
			array[17, 4] = "134.000M";
			array[17, 5] = "NO";
			array[18, 0] = "19";
			array[18, 1] = "LOW 2";
			array[18, 2] = "255";
			array[18, 3] = "202";
			array[18, 4] = "136.000M";
			array[18, 5] = "NO";
			array[19, 0] = "20";
			array[19, 1] = "LOW 3";
			array[19, 2] = "255";
			array[19, 3] = "202";
			array[19, 4] = "138.000M";
			array[19, 5] = "NO";
			array[20, 0] = "21";
			array[20, 1] = "LOW 4";
			array[20, 2] = "255";
			array[20, 3] = "202";
			array[20, 4] = "140.000M";
			array[20, 5] = "NO";
			array[21, 0] = "22";
			array[21, 1] = "LOW 5";
			array[21, 2] = "255";
			array[21, 3] = "202";
			array[21, 4] = "142.000M";
			array[21, 5] = "NO";
			array[22, 0] = "23";
			array[22, 1] = "LOW 6";
			array[22, 2] = "255";
			array[22, 3] = "202";
			array[22, 4] = "144.000M";
			array[22, 5] = "NO";
			array[23, 0] = "24";
			array[23, 1] = "LOW 7";
			array[23, 2] = "255";
			array[23, 3] = "202";
			array[23, 4] = "146.000M";
			array[23, 5] = "NO";
			array[24, 0] = "25";
			array[24, 1] = "LOW 8";
			array[24, 2] = "255";
			array[24, 3] = "202";
			array[24, 4] = "148.000M";
			array[24, 5] = "NO";
			array[25, 0] = "26";
			array[25, 1] = "LOW 9";
			array[25, 2] = "255";
			array[25, 3] = "202";
			array[25, 4] = "150.000M";
			array[25, 5] = "NO";
			array[26, 0] = "27";
			array[26, 1] = "LOW 10";
			array[26, 2] = "255";
			array[26, 3] = "202";
			array[26, 4] = "152.000M";
			array[26, 5] = "NO";
			array[27, 0] = "28";
			array[27, 1] = "LOW 11";
			array[27, 2] = "255";
			array[27, 3] = "202";
			array[27, 4] = "154.000M";
			array[27, 5] = "NO";
			array[28, 0] = "29";
			array[28, 1] = "LOW 12";
			array[28, 2] = "255";
			array[28, 3] = "202";
			array[28, 4] = "156.000M";
			array[28, 5] = "NO";
			array[29, 0] = "30";
			array[29, 1] = "LOW 13";
			array[29, 2] = "255";
			array[29, 3] = "202";
			array[29, 4] = "158.000M";
			array[29, 5] = "NO";
			array[30, 0] = "31";
			array[30, 1] = "LOW 14";
			array[30, 2] = "255";
			array[30, 3] = "202";
			array[30, 4] = "160.000M";
			array[30, 5] = "NO";
			array[31, 0] = "32";
			array[31, 1] = "LOW 15";
			array[31, 2] = "255";
			array[31, 3] = "202";
			array[31, 4] = "162.000M";
			array[31, 5] = "NO";
			array[32, 0] = "33";
			array[32, 1] = "LOW 16";
			array[32, 2] = "255";
			array[32, 3] = "202";
			array[32, 4] = "164.000M";
			array[32, 5] = "NO";
			array[33, 0] = "34";
			array[33, 1] = "LOW 17";
			array[33, 2] = "255";
			array[33, 3] = "202";
			array[33, 4] = "166.000M";
			array[33, 5] = "NO";
			array[34, 0] = "35";
			array[34, 1] = "LOW 18";
			array[34, 2] = "255";
			array[34, 3] = "202";
			array[34, 4] = "168.000M";
			array[34, 5] = "NO";
			array[35, 0] = "36";
			array[35, 1] = "LOW 19";
			array[35, 2] = "255";
			array[35, 3] = "202";
			array[35, 4] = "170.000M";
			array[35, 5] = "NO";
			array[36, 0] = "37";
			array[36, 1] = "LOW 20";
			array[36, 2] = "255";
			array[36, 3] = "202";
			array[36, 4] = "172.000M";
			array[36, 5] = "NO";
			array[37, 0] = "38";
			array[37, 1] = "LOW 21";
			array[37, 2] = "255";
			array[37, 3] = "202";
			array[37, 4] = "174.000M";
			array[37, 5] = "NO";
			array[38, 0] = "39";
			array[38, 1] = "MID\t1";
			array[38, 2] = "255";
			array[38, 3] = "202";
			array[38, 4] = "134.000M";
			array[38, 5] = "NO";
			array[39, 0] = "40";
			array[39, 1] = "MID\t2";
			array[39, 2] = "255";
			array[39, 3] = "202";
			array[39, 4] = "136.000M";
			array[39, 5] = "NO";
			array[40, 0] = "41";
			array[40, 1] = "MID\t3";
			array[40, 2] = "255";
			array[40, 3] = "202";
			array[40, 4] = "138.000M";
			array[40, 5] = "否";
			array[41, 0] = "42";
			array[41, 1] = "MID\t4";
			array[41, 2] = "255";
			array[41, 3] = "202";
			array[41, 4] = "140.000M";
			array[41, 5] = "否";
			array[42, 0] = "43";
			array[42, 1] = "MID\t5";
			array[42, 2] = "255";
			array[42, 3] = "202";
			array[42, 4] = "142.000M";
			array[42, 5] = "否";
			array[43, 0] = "44";
			array[43, 1] = "MID\t6";
			array[43, 2] = "255";
			array[43, 3] = "202";
			array[43, 4] = "144.000M";
			array[43, 5] = "否";
			array[44, 0] = "45";
			array[44, 1] = "MID\t7";
			array[44, 2] = "255";
			array[44, 3] = "202";
			array[44, 4] = "146.000M";
			array[44, 5] = "否";
			array[45, 0] = "46";
			array[45, 1] = "MID\t8";
			array[45, 2] = "255";
			array[45, 3] = "202";
			array[45, 4] = "148.000M";
			array[45, 5] = "否";
			array[46, 0] = "47";
			array[46, 1] = "MID\t9";
			array[46, 2] = "255";
			array[46, 3] = "202";
			array[46, 4] = "150.000M";
			array[46, 5] = "否";
			array[47, 0] = "48";
			array[47, 1] = "MID\t10";
			array[47, 2] = "255";
			array[47, 3] = "202";
			array[47, 4] = "152.000M";
			array[47, 5] = "否";
			array[48, 0] = "49";
			array[48, 1] = "MID\t11";
			array[48, 2] = "255";
			array[48, 3] = "202";
			array[48, 4] = "154.000M";
			array[48, 5] = "否";
			array[49, 0] = "50";
			array[49, 1] = "MID\t12";
			array[49, 2] = "255";
			array[49, 3] = "202";
			array[49, 4] = "156.000M";
			array[49, 5] = "否";
			array[50, 0] = "51";
			array[50, 1] = "MID\t13";
			array[50, 2] = "255";
			array[50, 3] = "202";
			array[50, 4] = "158.000M";
			array[50, 5] = "否";
			array[51, 0] = "52";
			array[51, 1] = "MID\t14";
			array[51, 2] = "255";
			array[51, 3] = "202";
			array[51, 4] = "160.000M";
			array[51, 5] = "否";
			array[52, 0] = "53";
			array[52, 1] = "MID\t15";
			array[52, 2] = "255";
			array[52, 3] = "202";
			array[52, 4] = "162.000M";
			array[52, 5] = "否";
			array[53, 0] = "54";
			array[53, 1] = "MID\t16";
			array[53, 2] = "255";
			array[53, 3] = "202";
			array[53, 4] = "164.000M";
			array[53, 5] = "否";
			array[54, 0] = "55";
			array[54, 1] = "MID\t17";
			array[54, 2] = "255";
			array[54, 3] = "202";
			array[54, 4] = "166.000M";
			array[54, 5] = "否";
			array[55, 0] = "56";
			array[55, 1] = "MID\t18";
			array[55, 2] = "255";
			array[55, 3] = "202";
			array[55, 4] = "168.000M";
			array[55, 5] = "否";
			array[56, 0] = "57";
			array[56, 1] = "MID\t19";
			array[56, 2] = "255";
			array[56, 3] = "202";
			array[56, 4] = "170.000M";
			array[56, 5] = "否";
			array[57, 0] = "58";
			array[57, 1] = "MID\t20";
			array[57, 2] = "255";
			array[57, 3] = "202";
			array[57, 4] = "172.000M";
			array[57, 5] = "否";
			array[58, 0] = "59";
			array[58, 1] = "MID\t21";
			array[58, 2] = "255";
			array[58, 3] = "202";
			array[58, 4] = "174.000M";
			array[58, 5] = "否";
			array[59, 0] = "60";
			array[59, 1] = "HIG\t1";
			array[59, 2] = "255";
			array[59, 3] = "202";
			array[59, 4] = "134.000M";
			array[59, 5] = "否";
			array[60, 0] = "61";
			array[60, 1] = "HIG\t2";
			array[60, 2] = "255";
			array[60, 3] = "202";
			array[60, 4] = "136.000M";
			array[60, 5] = "否";
			array[61, 0] = "62";
			array[61, 1] = "HIG\t3";
			array[61, 2] = "255";
			array[61, 3] = "202";
			array[61, 4] = "138.000M";
			array[61, 5] = "否";
			array[62, 0] = "63";
			array[62, 1] = "HIG\t4";
			array[62, 2] = "255";
			array[62, 3] = "202";
			array[62, 4] = "140.000M";
			array[62, 5] = "否";
			array[63, 0] = "64";
			array[63, 1] = "HIG\t5";
			array[63, 2] = "255";
			array[63, 3] = "202";
			array[63, 4] = "142.000M";
			array[63, 5] = "否";
			array[64, 0] = "65";
			array[64, 1] = "HIG\t6";
			array[64, 2] = "255";
			array[64, 3] = "202";
			array[64, 4] = "144.000M";
			array[64, 5] = "否";
			array[65, 0] = "66";
			array[65, 1] = "HIG\t7";
			array[65, 2] = "255";
			array[65, 3] = "202";
			array[65, 4] = "146.000M";
			array[65, 5] = "否";
			array[66, 0] = "67";
			array[66, 1] = "HIG\t8";
			array[66, 2] = "255";
			array[66, 3] = "202";
			array[66, 4] = "148.000M";
			array[66, 5] = "否";
			array[67, 0] = "68";
			array[67, 1] = "HIG\t9";
			array[67, 2] = "255";
			array[67, 3] = "202";
			array[67, 4] = "150.000M";
			array[67, 5] = "否";
			array[68, 0] = "69";
			array[68, 1] = "HIG\t10";
			array[68, 2] = "255";
			array[68, 3] = "202";
			array[68, 4] = "152.000M";
			array[68, 5] = "否";
			array[69, 0] = "70";
			array[69, 1] = "HIG\t11";
			array[69, 2] = "255";
			array[69, 3] = "202";
			array[69, 4] = "154.000M";
			array[69, 5] = "否";
			array[70, 0] = "71";
			array[70, 1] = "HIG\t12";
			array[70, 2] = "255";
			array[70, 3] = "202";
			array[70, 4] = "156.000M";
			array[70, 5] = "否";
			array[71, 0] = "72";
			array[71, 1] = "HIG\t13";
			array[71, 2] = "255";
			array[71, 3] = "202";
			array[71, 4] = "158.000M";
			array[71, 5] = "否";
			array[72, 0] = "73";
			array[72, 1] = "HIG\t14";
			array[72, 2] = "255";
			array[72, 3] = "202";
			array[72, 4] = "160.000M";
			array[72, 5] = "否";
			array[73, 0] = "74";
			array[73, 1] = "HIG\t15";
			array[73, 2] = "255";
			array[73, 3] = "202";
			array[73, 4] = "162.000M";
			array[73, 5] = "否";
			array[74, 0] = "75";
			array[74, 1] = "HIG\t16";
			array[74, 2] = "255";
			array[74, 3] = "202";
			array[74, 4] = "164.000M";
			array[74, 5] = "否";
			array[75, 0] = "76";
			array[75, 1] = "HIG\t17";
			array[75, 2] = "255";
			array[75, 3] = "202";
			array[75, 4] = "166.000M";
			array[75, 5] = "否";
			array[76, 0] = "77";
			array[76, 1] = "HIG\t18";
			array[76, 2] = "255";
			array[76, 3] = "202";
			array[76, 4] = "168.000M";
			array[76, 5] = "否";
			array[77, 0] = "78";
			array[77, 1] = "HIG\t19";
			array[77, 2] = "255";
			array[77, 3] = "202";
			array[77, 4] = "170.000M";
			array[77, 5] = "否";
			array[78, 0] = "79";
			array[78, 1] = "HIG\t20";
			array[78, 2] = "255";
			array[78, 3] = "202";
			array[78, 4] = "172.000M";
			array[78, 5] = "否";
			array[79, 0] = "80";
			array[79, 1] = "HIG\t21";
			array[79, 2] = "255";
			array[79, 3] = "202";
			array[79, 4] = "174.000M";
			array[79, 5] = "否";
			array[80, 0] = "81";
			array[80, 1] = "DEV 1";
			array[80, 2] = "255";
			array[80, 3] = "202";
			array[80, 4] = "134.000M";
			array[80, 5] = "否";
			array[81, 0] = "82";
			array[81, 1] = "DEV 2";
			array[81, 2] = "255";
			array[81, 3] = "202";
			array[81, 4] = "154.000M";
			array[81, 5] = "否";
			array[82, 0] = "83";
			array[82, 1] = "DEV 3";
			array[82, 2] = "255";
			array[82, 3] = "202";
			array[82, 4] = "174.000M";
			array[82, 5] = "否";
			array[83, 0] = "84";
			array[83, 1] = "DCS 023N";
			array[83, 2] = "255";
			array[83, 3] = "202";
			array[83, 4] = "134.000M";
			array[83, 5] = "否";
			array[84, 0] = "85";
			array[84, 1] = "DCS 023N";
			array[84, 2] = "255";
			array[84, 3] = "202";
			array[84, 4] = "154.000M";
			array[84, 5] = "否";
			array[85, 0] = "86";
			array[85, 1] = "DCS 023N";
			array[85, 2] = "255";
			array[85, 3] = "202";
			array[85, 4] = "174.000M";
			array[85, 5] = "否";
			array[86, 0] = "87";
			array[86, 1] = "CTC 62.5HZ";
			array[86, 2] = "255";
			array[86, 3] = "202";
			array[86, 4] = "134.000M";
			array[86, 5] = "否";
			array[87, 0] = "88";
			array[87, 1] = "CTC 62.5HZ";
			array[87, 2] = "255";
			array[87, 3] = "202";
			array[87, 4] = "154.000M";
			array[87, 5] = "否";
			array[88, 0] = "89";
			array[88, 1] = "CTC 62.5HZ";
			array[88, 2] = "255";
			array[88, 3] = "202";
			array[88, 4] = "174.000M";
			array[88, 5] = "否";
			array[89, 0] = "90";
			array[89, 1] = "CTC 91.5HZ";
			array[89, 2] = "255";
			array[89, 3] = "202";
			array[89, 4] = "134.000M";
			array[89, 5] = "否";
			array[90, 0] = "91";
			array[90, 1] = "CTC 91.5HZ";
			array[90, 2] = "255";
			array[90, 3] = "202";
			array[90, 4] = "154.000M";
			array[90, 5] = "否";
			array[91, 0] = "92";
			array[91, 1] = "CTC  91.5HZ";
			array[91, 2] = "255";
			array[91, 3] = "202";
			array[91, 4] = "174.000M";
			array[91, 5] = "否";
			array[92, 0] = "93";
			array[92, 1] = "CTC 151.4HZ";
			array[92, 2] = "255";
			array[92, 3] = "202";
			array[92, 4] = "134.000M";
			array[92, 5] = "否";
			array[93, 0] = "94";
			array[93, 1] = "CTC 151.4HZ";
			array[93, 2] = "255";
			array[93, 3] = "202";
			array[93, 4] = "154.000M";
			array[93, 5] = "否";
			array[94, 0] = "95";
			array[94, 1] = "CTC 151.4HZ";
			array[94, 2] = "255";
			array[94, 3] = "202";
			array[94, 4] = "174.000M";
			array[94, 5] = "否";
			array[95, 0] = "96";
			array[95, 1] = "CTC 192.8HZ";
			array[95, 2] = "255";
			array[95, 3] = "202";
			array[95, 4] = "134.000M";
			array[95, 5] = "否";
			array[96, 0] = "97";
			array[96, 1] = "CTC  192.8HZ";
			array[96, 2] = "255";
			array[96, 3] = "202";
			array[96, 4] = "154.000M";
			array[96, 5] = "否";
			array[97, 0] = "98";
			array[97, 1] = "CTC  192.8HZ";
			array[97, 2] = "255";
			array[97, 3] = "202";
			array[97, 4] = "174.000M";
			array[97, 5] = "否";
			array[98, 0] = "99";
			array[98, 1] = "CTC 254.1HZ";
			array[98, 2] = "255";
			array[98, 3] = "202";
			array[98, 4] = "134.000M";
			array[98, 5] = "否";
			array[99, 0] = "100";
			array[99, 1] = "CTC  254.1HZ";
			array[99, 2] = "255";
			array[99, 3] = "202";
			array[99, 4] = "154.000M";
			array[99, 5] = "否";
			array[100, 0] = "101";
			array[100, 1] = "CTC  254.1HZ";
			array[100, 2] = "255";
			array[100, 3] = "202";
			array[100, 4] = "174.000M";
			array[100, 5] = "否";
			array[101, 0] = "102";
			array[101, 1] = "DTMF DEV1";
			array[101, 2] = "255";
			array[101, 3] = "202";
			array[101, 4] = "134.000M";
			array[101, 5] = "否";
			array[102, 0] = "103";
			array[102, 1] = "DTMF DEV2";
			array[102, 2] = "255";
			array[102, 3] = "202";
			array[102, 4] = "154.000M";
			array[102, 5] = "否";
			array[103, 0] = "104";
			array[103, 1] = "DTMF DEV3";
			array[103, 2] = "255";
			array[103, 3] = "202";
			array[103, 4] = "174.000M";
			array[103, 5] = "否";
			array[104, 0] = "105";
			array[104, 1] = "1750 DEV1";
			array[104, 2] = "255";
			array[104, 3] = "202";
			array[104, 4] = "134.000M";
			array[104, 5] = "否";
			array[105, 0] = "106";
			array[105, 1] = "1750 DEV2";
			array[105, 2] = "255";
			array[105, 3] = "202";
			array[105, 4] = "154.000M";
			array[105, 5] = "否";
			array[106, 0] = "107";
			array[106, 1] = "1750 DEV3";
			array[106, 2] = "255";
			array[106, 3] = "202";
			array[106, 4] = "174.000M";
			array[106, 5] = "否";
			array[107, 0] = "108";
			array[107, 1] = "Nar SQL";
			array[107, 2] = "255";
			array[107, 3] = "202";
			array[107, 4] = "154.025M";
			array[107, 5] = "否";
			this.ConStrTable11 = array;
			array = new string[108, 6];
			array[0, 0] = "1";
			array[0, 1] = "接收灵敏度1";
			array[0, 2] = "255";
			array[0, 3] = "202";
			array[0, 4] = "134.025M";
			array[0, 5] = "否";
			array[1, 0] = "2";
			array[1, 1] = "接收灵敏度2";
			array[1, 2] = "255";
			array[1, 3] = "202";
			array[1, 4] = "139.025M";
			array[1, 5] = "否";
			array[2, 0] = "3";
			array[2, 1] = "接收灵敏度3";
			array[2, 2] = "255";
			array[2, 3] = "202";
			array[2, 4] = "144.025M";
			array[2, 5] = "否";
			array[3, 0] = "4";
			array[3, 1] = "AM_Sql_1 1";
			array[3, 2] = "255";
			array[3, 3] = "202";
			array[3, 4] = "108.025M";
			array[3, 5] = "否";
			array[4, 0] = "5";
			array[4, 1] = "AM_Sql_1 2";
			array[4, 2] = "255";
			array[4, 3] = "202";
			array[4, 4] = "122.025M";
			array[4, 5] = "否";
			array[5, 0] = "6";
			array[5, 1] = "AM_Sql_1 3";
			array[5, 2] = "255";
			array[5, 3] = "202";
			array[5, 4] = "135.987M";
			array[5, 5] = "否";
			array[6, 0] = "7";
			array[6, 1] = "AM_Sql_9 1";
			array[6, 2] = "255";
			array[6, 3] = "202";
			array[6, 4] = "108.025M";
			array[6, 5] = "否";
			array[7, 0] = "8";
			array[7, 1] = "AM_Sql_9 2";
			array[7, 2] = "255";
			array[7, 3] = "202";
			array[7, 4] = "122.025M";
			array[7, 5] = "否";
			array[8, 0] = "9";
			array[8, 1] = "AM_Sql_9 3";
			array[8, 2] = "255";
			array[8, 3] = "202";
			array[8, 4] = "135.987M";
			array[8, 5] = "否";
			array[9, 0] = "10";
			array[9, 1] = "Sql_1 1";
			array[9, 2] = "255";
			array[9, 3] = "202";
			array[9, 4] = "134.025M";
			array[9, 5] = "否";
			array[10, 0] = "11";
			array[10, 1] = "Sql_1 2";
			array[10, 2] = "255";
			array[10, 3] = "202";
			array[10, 4] = "154.025M";
			array[10, 5] = "否";
			array[11, 0] = "12";
			array[11, 1] = "Sql_1 3";
			array[11, 2] = "255";
			array[11, 3] = "202";
			array[11, 4] = "173.9875M";
			array[11, 5] = "否";
			array[12, 0] = "13";
			array[12, 1] = "Sql_9 3";
			array[12, 2] = "255";
			array[12, 3] = "202";
			array[12, 4] = "134.025M";
			array[12, 5] = "否";
			array[13, 0] = "14";
			array[13, 1] = "Sql_9 4";
			array[13, 2] = "255";
			array[13, 3] = "202";
			array[13, 4] = "154.025M";
			array[13, 5] = "否";
			array[14, 0] = "15";
			array[14, 1] = "Sql_9 5";
			array[14, 2] = "255";
			array[14, 3] = "202";
			array[14, 4] = "173.975M";
			array[14, 5] = "否";
			array[15, 0] = "16";
			array[15, 1] = "1格场强指示";
			array[15, 2] = "255";
			array[15, 3] = "202";
			array[15, 4] = "154.025M";
			array[15, 5] = "是";
			array[16, 0] = "17";
			array[16, 1] = "满格场强指示";
			array[16, 2] = "255";
			array[16, 3] = "202";
			array[16, 4] = "154.025M";
			array[16, 5] = "是";
			array[17, 0] = "18";
			array[17, 1] = "低功率1";
			array[17, 2] = "255";
			array[17, 3] = "202";
			array[17, 4] = "134.000M";
			array[17, 5] = "否";
			array[18, 0] = "19";
			array[18, 1] = "低功率2";
			array[18, 2] = "255";
			array[18, 3] = "202";
			array[18, 4] = "136.000M";
			array[18, 5] = "否";
			array[19, 0] = "20";
			array[19, 1] = "低功率3";
			array[19, 2] = "255";
			array[19, 3] = "202";
			array[19, 4] = "138.000M";
			array[19, 5] = "否";
			array[20, 0] = "21";
			array[20, 1] = "低功率4";
			array[20, 2] = "255";
			array[20, 3] = "202";
			array[20, 4] = "140.000M";
			array[20, 5] = "否";
			array[21, 0] = "22";
			array[21, 1] = "低功率5";
			array[21, 2] = "255";
			array[21, 3] = "202";
			array[21, 4] = "142.000M";
			array[21, 5] = "否";
			array[22, 0] = "23";
			array[22, 1] = "低功率6";
			array[22, 2] = "255";
			array[22, 3] = "202";
			array[22, 4] = "144.000M";
			array[22, 5] = "否";
			array[23, 0] = "24";
			array[23, 1] = "低功率7";
			array[23, 2] = "255";
			array[23, 3] = "202";
			array[23, 4] = "146.000M";
			array[23, 5] = "否";
			array[24, 0] = "25";
			array[24, 1] = "低功率8";
			array[24, 2] = "255";
			array[24, 3] = "202";
			array[24, 4] = "148.000M";
			array[24, 5] = "否";
			array[25, 0] = "26";
			array[25, 1] = "低功率9";
			array[25, 2] = "255";
			array[25, 3] = "202";
			array[25, 4] = "150.000M";
			array[25, 5] = "否";
			array[26, 0] = "27";
			array[26, 1] = "低功率10";
			array[26, 2] = "255";
			array[26, 3] = "202";
			array[26, 4] = "152.000M";
			array[26, 5] = "否";
			array[27, 0] = "28";
			array[27, 1] = "低功率11";
			array[27, 2] = "255";
			array[27, 3] = "202";
			array[27, 4] = "154.000M";
			array[27, 5] = "否";
			array[28, 0] = "29";
			array[28, 1] = "低功率12";
			array[28, 2] = "255";
			array[28, 3] = "202";
			array[28, 4] = "156.000M";
			array[28, 5] = "否";
			array[29, 0] = "30";
			array[29, 1] = "低功率13";
			array[29, 2] = "255";
			array[29, 3] = "202";
			array[29, 4] = "158.000M";
			array[29, 5] = "否";
			array[30, 0] = "31";
			array[30, 1] = "低功率14";
			array[30, 2] = "255";
			array[30, 3] = "202";
			array[30, 4] = "160.000M";
			array[30, 5] = "否";
			array[31, 0] = "32";
			array[31, 1] = "低功率15";
			array[31, 2] = "255";
			array[31, 3] = "202";
			array[31, 4] = "162.000M";
			array[31, 5] = "否";
			array[32, 0] = "33";
			array[32, 1] = "低功率16";
			array[32, 2] = "255";
			array[32, 3] = "202";
			array[32, 4] = "164.000M";
			array[32, 5] = "否";
			array[33, 0] = "34";
			array[33, 1] = "低功率17";
			array[33, 2] = "255";
			array[33, 3] = "202";
			array[33, 4] = "166.000M";
			array[33, 5] = "否";
			array[34, 0] = "35";
			array[34, 1] = "低功率18";
			array[34, 2] = "255";
			array[34, 3] = "202";
			array[34, 4] = "168.000M";
			array[34, 5] = "否";
			array[35, 0] = "36";
			array[35, 1] = "低功率19";
			array[35, 2] = "255";
			array[35, 3] = "202";
			array[35, 4] = "170.000M";
			array[35, 5] = "否";
			array[36, 0] = "37";
			array[36, 1] = "低功率20";
			array[36, 2] = "255";
			array[36, 3] = "202";
			array[36, 4] = "172.000M";
			array[36, 5] = "否";
			array[37, 0] = "38";
			array[37, 1] = "低功率21";
			array[37, 2] = "255";
			array[37, 3] = "202";
			array[37, 4] = "174.000M";
			array[37, 5] = "否";
			array[38, 0] = "39";
			array[38, 1] = "中功率1";
			array[38, 2] = "255";
			array[38, 3] = "202";
			array[38, 4] = "134.000M";
			array[38, 5] = "否";
			array[39, 0] = "40";
			array[39, 1] = "中功率2";
			array[39, 2] = "255";
			array[39, 3] = "202";
			array[39, 4] = "136.000M";
			array[39, 5] = "否";
			array[40, 0] = "41";
			array[40, 1] = "中功率3";
			array[40, 2] = "255";
			array[40, 3] = "202";
			array[40, 4] = "138.000M";
			array[40, 5] = "否";
			array[41, 0] = "42";
			array[41, 1] = "中功率4";
			array[41, 2] = "255";
			array[41, 3] = "202";
			array[41, 4] = "140.000M";
			array[41, 5] = "否";
			array[42, 0] = "43";
			array[42, 1] = "中功率5";
			array[42, 2] = "255";
			array[42, 3] = "202";
			array[42, 4] = "142.000M";
			array[42, 5] = "否";
			array[43, 0] = "44";
			array[43, 1] = "中功率6";
			array[43, 2] = "255";
			array[43, 3] = "202";
			array[43, 4] = "144.000M";
			array[43, 5] = "否";
			array[44, 0] = "45";
			array[44, 1] = "中功率7";
			array[44, 2] = "255";
			array[44, 3] = "202";
			array[44, 4] = "146.000M";
			array[44, 5] = "否";
			array[45, 0] = "46";
			array[45, 1] = "中功率8";
			array[45, 2] = "255";
			array[45, 3] = "202";
			array[45, 4] = "148.000M";
			array[45, 5] = "否";
			array[46, 0] = "47";
			array[46, 1] = "中功率9";
			array[46, 2] = "255";
			array[46, 3] = "202";
			array[46, 4] = "150.000M";
			array[46, 5] = "否";
			array[47, 0] = "48";
			array[47, 1] = "中功率10";
			array[47, 2] = "255";
			array[47, 3] = "202";
			array[47, 4] = "152.000M";
			array[47, 5] = "否";
			array[48, 0] = "49";
			array[48, 1] = "中功率11";
			array[48, 2] = "255";
			array[48, 3] = "202";
			array[48, 4] = "154.000M";
			array[48, 5] = "否";
			array[49, 0] = "50";
			array[49, 1] = "中功率12";
			array[49, 2] = "255";
			array[49, 3] = "202";
			array[49, 4] = "156.000M";
			array[49, 5] = "否";
			array[50, 0] = "51";
			array[50, 1] = "中功率13";
			array[50, 2] = "255";
			array[50, 3] = "202";
			array[50, 4] = "158.000M";
			array[50, 5] = "否";
			array[51, 0] = "52";
			array[51, 1] = "中功率14";
			array[51, 2] = "255";
			array[51, 3] = "202";
			array[51, 4] = "160.000M";
			array[51, 5] = "否";
			array[52, 0] = "53";
			array[52, 1] = "中功率15";
			array[52, 2] = "255";
			array[52, 3] = "202";
			array[52, 4] = "162.000M";
			array[52, 5] = "否";
			array[53, 0] = "54";
			array[53, 1] = "中功率16";
			array[53, 2] = "255";
			array[53, 3] = "202";
			array[53, 4] = "164.000M";
			array[53, 5] = "否";
			array[54, 0] = "55";
			array[54, 1] = "中功率17";
			array[54, 2] = "255";
			array[54, 3] = "202";
			array[54, 4] = "166.000M";
			array[54, 5] = "否";
			array[55, 0] = "56";
			array[55, 1] = "中功率18";
			array[55, 2] = "255";
			array[55, 3] = "202";
			array[55, 4] = "168.000M";
			array[55, 5] = "否";
			array[56, 0] = "57";
			array[56, 1] = "中功率19";
			array[56, 2] = "255";
			array[56, 3] = "202";
			array[56, 4] = "170.000M";
			array[56, 5] = "否";
			array[57, 0] = "58";
			array[57, 1] = "中功率20";
			array[57, 2] = "255";
			array[57, 3] = "202";
			array[57, 4] = "172.000M";
			array[57, 5] = "否";
			array[58, 0] = "59";
			array[58, 1] = "中功率21";
			array[58, 2] = "255";
			array[58, 3] = "202";
			array[58, 4] = "174.000M";
			array[58, 5] = "否";
			array[59, 0] = "60";
			array[59, 1] = "高功率1";
			array[59, 2] = "255";
			array[59, 3] = "202";
			array[59, 4] = "134.000M";
			array[59, 5] = "否";
			array[60, 0] = "61";
			array[60, 1] = "高功率2";
			array[60, 2] = "255";
			array[60, 3] = "202";
			array[60, 4] = "136.000M";
			array[60, 5] = "否";
			array[61, 0] = "62";
			array[61, 1] = "高功率3";
			array[61, 2] = "255";
			array[61, 3] = "202";
			array[61, 4] = "138.000M";
			array[61, 5] = "否";
			array[62, 0] = "63";
			array[62, 1] = "高功率4";
			array[62, 2] = "255";
			array[62, 3] = "202";
			array[62, 4] = "140.000M";
			array[62, 5] = "否";
			array[63, 0] = "64";
			array[63, 1] = "高功率5";
			array[63, 2] = "255";
			array[63, 3] = "202";
			array[63, 4] = "142.000M";
			array[63, 5] = "否";
			array[64, 0] = "65";
			array[64, 1] = "高功率6";
			array[64, 2] = "255";
			array[64, 3] = "202";
			array[64, 4] = "144.000M";
			array[64, 5] = "否";
			array[65, 0] = "66";
			array[65, 1] = "高功率7";
			array[65, 2] = "255";
			array[65, 3] = "202";
			array[65, 4] = "146.000M";
			array[65, 5] = "否";
			array[66, 0] = "67";
			array[66, 1] = "高功率8";
			array[66, 2] = "255";
			array[66, 3] = "202";
			array[66, 4] = "148.000M";
			array[66, 5] = "否";
			array[67, 0] = "68";
			array[67, 1] = "高功率9";
			array[67, 2] = "255";
			array[67, 3] = "202";
			array[67, 4] = "150.000M";
			array[67, 5] = "否";
			array[68, 0] = "69";
			array[68, 1] = "高功率10";
			array[68, 2] = "255";
			array[68, 3] = "202";
			array[68, 4] = "152.000M";
			array[68, 5] = "否";
			array[69, 0] = "70";
			array[69, 1] = "高功率11";
			array[69, 2] = "255";
			array[69, 3] = "202";
			array[69, 4] = "154.000M";
			array[69, 5] = "否";
			array[70, 0] = "71";
			array[70, 1] = "高功率12";
			array[70, 2] = "255";
			array[70, 3] = "202";
			array[70, 4] = "156.000M";
			array[70, 5] = "否";
			array[71, 0] = "72";
			array[71, 1] = "高功率13";
			array[71, 2] = "255";
			array[71, 3] = "202";
			array[71, 4] = "158.000M";
			array[71, 5] = "否";
			array[72, 0] = "73";
			array[72, 1] = "高功率14";
			array[72, 2] = "255";
			array[72, 3] = "202";
			array[72, 4] = "160.000M";
			array[72, 5] = "否";
			array[73, 0] = "74";
			array[73, 1] = "高功率15";
			array[73, 2] = "255";
			array[73, 3] = "202";
			array[73, 4] = "162.000M";
			array[73, 5] = "否";
			array[74, 0] = "75";
			array[74, 1] = "高功率16";
			array[74, 2] = "255";
			array[74, 3] = "202";
			array[74, 4] = "164.000M";
			array[74, 5] = "否";
			array[75, 0] = "76";
			array[75, 1] = "高功率17";
			array[75, 2] = "255";
			array[75, 3] = "202";
			array[75, 4] = "166.000M";
			array[75, 5] = "否";
			array[76, 0] = "77";
			array[76, 1] = "高功率18";
			array[76, 2] = "255";
			array[76, 3] = "202";
			array[76, 4] = "168.000M";
			array[76, 5] = "否";
			array[77, 0] = "78";
			array[77, 1] = "高功率19";
			array[77, 2] = "255";
			array[77, 3] = "202";
			array[77, 4] = "170.000M";
			array[77, 5] = "否";
			array[78, 0] = "79";
			array[78, 1] = "高功率20";
			array[78, 2] = "255";
			array[78, 3] = "202";
			array[78, 4] = "172.000M";
			array[78, 5] = "否";
			array[79, 0] = "80";
			array[79, 1] = "高功率21";
			array[79, 2] = "255";
			array[79, 3] = "202";
			array[79, 4] = "174.000M";
			array[79, 5] = "否";
			array[80, 0] = "81";
			array[80, 1] = "发射频偏1";
			array[80, 2] = "255";
			array[80, 3] = "202";
			array[80, 4] = "134.000M";
			array[80, 5] = "否";
			array[81, 0] = "82";
			array[81, 1] = "发射频偏2";
			array[81, 2] = "255";
			array[81, 3] = "202";
			array[81, 4] = "154.000M";
			array[81, 5] = "否";
			array[82, 0] = "83";
			array[82, 1] = "发射频偏3";
			array[82, 2] = "255";
			array[82, 3] = "202";
			array[82, 4] = "174.000M";
			array[82, 5] = "否";
			array[83, 0] = "84";
			array[83, 1] = "数字023N";
			array[83, 2] = "255";
			array[83, 3] = "202";
			array[83, 4] = "134.000M";
			array[83, 5] = "否";
			array[84, 0] = "85";
			array[84, 1] = "数字023N";
			array[84, 2] = "255";
			array[84, 3] = "202";
			array[84, 4] = "154.000M";
			array[84, 5] = "否";
			array[85, 0] = "86";
			array[85, 1] = "数字023N";
			array[85, 2] = "255";
			array[85, 3] = "202";
			array[85, 4] = "174.000M";
			array[85, 5] = "否";
			array[86, 0] = "87";
			array[86, 1] = "CTC 62.5HZ";
			array[86, 2] = "255";
			array[86, 3] = "202";
			array[86, 4] = "134.000M";
			array[86, 5] = "否";
			array[87, 0] = "88";
			array[87, 1] = "CTC 62.5HZ";
			array[87, 2] = "255";
			array[87, 3] = "202";
			array[87, 4] = "154.000M";
			array[87, 5] = "否";
			array[88, 0] = "89";
			array[88, 1] = "CTC 62.5HZ";
			array[88, 2] = "255";
			array[88, 3] = "202";
			array[88, 4] = "174.000M";
			array[88, 5] = "否";
			array[89, 0] = "90";
			array[89, 1] = "CTC 91.5HZ";
			array[89, 2] = "255";
			array[89, 3] = "202";
			array[89, 4] = "134.000M";
			array[89, 5] = "否";
			array[90, 0] = "91";
			array[90, 1] = "CTC 91.5HZ";
			array[90, 2] = "255";
			array[90, 3] = "202";
			array[90, 4] = "154.000M";
			array[90, 5] = "否";
			array[91, 0] = "92";
			array[91, 1] = "CTC  91.5HZ";
			array[91, 2] = "255";
			array[91, 3] = "202";
			array[91, 4] = "174.000M";
			array[91, 5] = "否";
			array[92, 0] = "93";
			array[92, 1] = "CTC 151.4HZ";
			array[92, 2] = "255";
			array[92, 3] = "202";
			array[92, 4] = "134.000M";
			array[92, 5] = "否";
			array[93, 0] = "94";
			array[93, 1] = "CTC 151.4HZ";
			array[93, 2] = "255";
			array[93, 3] = "202";
			array[93, 4] = "154.000M";
			array[93, 5] = "否";
			array[94, 0] = "95";
			array[94, 1] = "CTC 151.4HZ";
			array[94, 2] = "255";
			array[94, 3] = "202";
			array[94, 4] = "174.000M";
			array[94, 5] = "否";
			array[95, 0] = "96";
			array[95, 1] = "CTC 192.8HZ";
			array[95, 2] = "255";
			array[95, 3] = "202";
			array[95, 4] = "134.000M";
			array[95, 5] = "否";
			array[96, 0] = "97";
			array[96, 1] = "CTC  192.8HZ";
			array[96, 2] = "255";
			array[96, 3] = "202";
			array[96, 4] = "154.000M";
			array[96, 5] = "否";
			array[97, 0] = "98";
			array[97, 1] = "CTC  192.8HZ";
			array[97, 2] = "255";
			array[97, 3] = "202";
			array[97, 4] = "174.000M";
			array[97, 5] = "否";
			array[98, 0] = "99";
			array[98, 1] = "CTC 254.1HZ";
			array[98, 2] = "255";
			array[98, 3] = "202";
			array[98, 4] = "134.000M";
			array[98, 5] = "否";
			array[99, 0] = "100";
			array[99, 1] = "CTC  254.1HZ";
			array[99, 2] = "255";
			array[99, 3] = "202";
			array[99, 4] = "154.000M";
			array[99, 5] = "否";
			array[100, 0] = "101";
			array[100, 1] = "CTC  254.1HZ";
			array[100, 2] = "255";
			array[100, 3] = "202";
			array[100, 4] = "174.000M";
			array[100, 5] = "否";
			array[101, 0] = "102";
			array[101, 1] = "DTMF 频偏1";
			array[101, 2] = "255";
			array[101, 3] = "202";
			array[101, 4] = "134.000M";
			array[101, 5] = "否";
			array[102, 0] = "103";
			array[102, 1] = "DTMF 频偏2";
			array[102, 2] = "255";
			array[102, 3] = "202";
			array[102, 4] = "154.000M";
			array[102, 5] = "否";
			array[103, 0] = "104";
			array[103, 1] = "DTMF 频偏3";
			array[103, 2] = "255";
			array[103, 3] = "202";
			array[103, 4] = "174.000M";
			array[103, 5] = "否";
			array[104, 0] = "105";
			array[104, 1] = "1750 频偏1";
			array[104, 2] = "255";
			array[104, 3] = "202";
			array[104, 4] = "134.000M";
			array[104, 5] = "否";
			array[105, 0] = "106";
			array[105, 1] = "1750 频偏2";
			array[105, 2] = "255";
			array[105, 3] = "202";
			array[105, 4] = "154.000M";
			array[105, 5] = "否";
			array[106, 0] = "107";
			array[106, 1] = "1750 频偏3";
			array[106, 2] = "255";
			array[106, 3] = "202";
			array[106, 4] = "174.000M";
			array[106, 5] = "否";
			array[107, 0] = "108";
			array[107, 1] = "窄带 静噪";
			array[107, 2] = "255";
			array[107, 3] = "202";
			array[107, 4] = "154.025M";
			array[107, 5] = "否";
			this.ConStrTable1 = array;
			this.ConStrTable1Num = new int[]
			{
				9,
				3,
				3,
				2,
				21,
				21,
				21,
				3,
				3,
				3,
				3,
				3,
				3,
				3,
				3,
				3,
				1
			};
			array = new string[149, 6];
			array[0, 0] = "1";
			array[0, 1] = "TUNE 1";
			array[0, 2] = "255";
			array[0, 3] = "202";
			array[0, 4] = "220.025M";
			array[0, 5] = "否";
			array[1, 0] = "2";
			array[1, 1] = "TUNE 2";
			array[1, 2] = "255";
			array[1, 3] = "202";
			array[1, 4] = "225.525M";
			array[1, 5] = "否";
			array[2, 0] = "3";
			array[2, 1] = "TUNE 3";
			array[2, 2] = "255";
			array[2, 3] = "202";
			array[2, 4] = "230.025M";
			array[2, 5] = "否";
			array[3, 0] = "4";
			array[3, 1] = "TUNE 4";
			array[3, 2] = "255";
			array[3, 3] = "202";
			array[3, 4] = "235.525M";
			array[3, 5] = "否";
			array[4, 0] = "5";
			array[4, 1] = "TUNE 5";
			array[4, 2] = "255";
			array[4, 3] = "202";
			array[4, 4] = "240.025M";
			array[4, 5] = "否";
			array[5, 0] = "6";
			array[5, 1] = "TUNE 6";
			array[5, 2] = "255";
			array[5, 3] = "202";
			array[5, 4] = "245.525M";
			array[5, 5] = "否";
			array[6, 0] = "7";
			array[6, 1] = "TUNE 7";
			array[6, 2] = "255";
			array[6, 3] = "202";
			array[6, 4] = "250.025M";
			array[6, 5] = "否";
			array[7, 0] = "8";
			array[7, 1] = "TUNE 8";
			array[7, 2] = "255";
			array[7, 3] = "202";
			array[7, 4] = "255.525M";
			array[7, 5] = "否";
			array[8, 0] = "9";
			array[8, 1] = "TUNE 9";
			array[8, 2] = "255";
			array[8, 3] = "202";
			array[8, 4] = "259.975M";
			array[8, 5] = "否";
			array[9, 0] = "1";
			array[9, 1] = "Sql_1 1";
			array[9, 2] = "255";
			array[9, 3] = "202";
			array[9, 4] = "200.025M";
			array[9, 5] = "否";
			array[10, 0] = "2";
			array[10, 1] = "Sql_1 2";
			array[10, 2] = "255";
			array[10, 3] = "202";
			array[10, 4] = "220.025M";
			array[10, 5] = "否";
			array[11, 0] = "3";
			array[11, 1] = "Sql_1 3";
			array[11, 2] = "255";
			array[11, 3] = "202";
			array[11, 4] = "240.025M";
			array[11, 5] = "否";
			array[12, 0] = "4";
			array[12, 1] = "Sql_1 4";
			array[12, 2] = "255";
			array[12, 3] = "202";
			array[12, 4] = "259.975M";
			array[12, 5] = "否";
			array[13, 0] = "5";
			array[13, 1] = "Sql_9 1";
			array[13, 2] = "255";
			array[13, 3] = "202";
			array[13, 4] = "200.025M";
			array[13, 5] = "否";
			array[14, 0] = "6";
			array[14, 1] = "Sql_9 2";
			array[14, 2] = "255";
			array[14, 3] = "202";
			array[14, 4] = "220.025M";
			array[14, 5] = "否";
			array[15, 0] = "7";
			array[15, 1] = "Sql_9 3";
			array[15, 2] = "255";
			array[15, 3] = "202";
			array[15, 4] = "240.025M";
			array[15, 5] = "否";
			array[16, 0] = "8";
			array[16, 1] = "Sql_9 4";
			array[16, 2] = "255";
			array[16, 3] = "202";
			array[16, 4] = "259.975M";
			array[16, 5] = "否";
			array[17, 0] = "9";
			array[17, 1] = "RSSI_1";
			array[17, 2] = "255";
			array[17, 3] = "202";
			array[17, 4] = "220.025M";
			array[17, 5] = "是";
			array[18, 0] = "10";
			array[18, 1] = "RSSI_FULL";
			array[18, 2] = "255";
			array[18, 3] = "202";
			array[18, 4] = "220.025M";
			array[18, 5] = "是";
			array[19, 0] = "11";
			array[19, 1] = "LOW 1";
			array[19, 2] = "255";
			array[19, 3] = "202";
			array[19, 4] = "200.000M";
			array[19, 5] = "否";
			array[20, 0] = "12";
			array[20, 1] = "LOW 2";
			array[20, 2] = "255";
			array[20, 3] = "202";
			array[20, 4] = "202.000M";
			array[20, 5] = "否";
			array[21, 0] = "13";
			array[21, 1] = "LOW 3";
			array[21, 2] = "255";
			array[21, 3] = "202";
			array[21, 4] = "204.000M";
			array[21, 5] = "否";
			array[22, 0] = "14";
			array[22, 1] = "LOW 4";
			array[22, 2] = "255";
			array[22, 3] = "202";
			array[22, 4] = "206.000M";
			array[22, 5] = "否";
			array[23, 0] = "15";
			array[23, 1] = "LOW 5";
			array[23, 2] = "255";
			array[23, 3] = "202";
			array[23, 4] = "208.000M";
			array[23, 5] = "否";
			array[24, 0] = "16";
			array[24, 1] = "LOW 6";
			array[24, 2] = "255";
			array[24, 3] = "202";
			array[24, 4] = "210.000M";
			array[24, 5] = "否";
			array[25, 0] = "17";
			array[25, 1] = "LOW 7";
			array[25, 2] = "255";
			array[25, 3] = "202";
			array[25, 4] = "212.000M";
			array[25, 5] = "否";
			array[26, 0] = "18";
			array[26, 1] = "LOW 8";
			array[26, 2] = "255";
			array[26, 3] = "202";
			array[26, 4] = "214.000M";
			array[26, 5] = "否";
			array[27, 0] = "19";
			array[27, 1] = "LOW 9";
			array[27, 2] = "255";
			array[27, 3] = "202";
			array[27, 4] = "216.000M";
			array[27, 5] = "否";
			array[28, 0] = "20";
			array[28, 1] = "LOW 10";
			array[28, 2] = "255";
			array[28, 3] = "202";
			array[28, 4] = "218.000M";
			array[28, 5] = "否";
			array[29, 0] = "21";
			array[29, 1] = "LOW 11";
			array[29, 2] = "255";
			array[29, 3] = "202";
			array[29, 4] = "220.000M";
			array[29, 5] = "否";
			array[30, 0] = "22";
			array[30, 1] = "LOW 12";
			array[30, 2] = "255";
			array[30, 3] = "202";
			array[30, 4] = "222.000M";
			array[30, 5] = "否";
			array[31, 0] = "23";
			array[31, 1] = "LOW 13";
			array[31, 2] = "255";
			array[31, 3] = "202";
			array[31, 4] = "224.000M";
			array[31, 5] = "否";
			array[32, 0] = "24";
			array[32, 1] = "LOW 14";
			array[32, 2] = "255";
			array[32, 3] = "202";
			array[32, 4] = "226.000M";
			array[32, 5] = "否";
			array[33, 0] = "25";
			array[33, 1] = "LOW 15";
			array[33, 2] = "255";
			array[33, 3] = "202";
			array[33, 4] = "228.000M";
			array[33, 5] = "否";
			array[34, 0] = "26";
			array[34, 1] = "LOW 16";
			array[34, 2] = "255";
			array[34, 3] = "202";
			array[34, 4] = "230.000M";
			array[34, 5] = "否";
			array[35, 0] = "27";
			array[35, 1] = "LOW 17";
			array[35, 2] = "255";
			array[35, 3] = "202";
			array[35, 4] = "232.000M";
			array[35, 5] = "否";
			array[36, 0] = "28";
			array[36, 1] = "LOW 18";
			array[36, 2] = "255";
			array[36, 3] = "202";
			array[36, 4] = "234.000M";
			array[36, 5] = "否";
			array[37, 0] = "29";
			array[37, 1] = "LOW 19";
			array[37, 2] = "255";
			array[37, 3] = "202";
			array[37, 4] = "236.000M";
			array[37, 5] = "否";
			array[38, 0] = "30";
			array[38, 1] = "LOW 20";
			array[38, 2] = "255";
			array[38, 3] = "202";
			array[38, 4] = "238.000M";
			array[38, 5] = "否";
			array[39, 0] = "31";
			array[39, 1] = "LOW 21";
			array[39, 2] = "255";
			array[39, 3] = "202";
			array[39, 4] = "240.000M";
			array[39, 5] = "否";
			array[40, 0] = "32";
			array[40, 1] = "LOW 22";
			array[40, 2] = "255";
			array[40, 3] = "202";
			array[40, 4] = "242.000M";
			array[40, 5] = "否";
			array[41, 0] = "33";
			array[41, 1] = "LOW 23";
			array[41, 2] = "255";
			array[41, 3] = "202";
			array[41, 4] = "244.000M";
			array[41, 5] = "否";
			array[42, 0] = "34";
			array[42, 1] = "LOW 24";
			array[42, 2] = "255";
			array[42, 3] = "202";
			array[42, 4] = "246.000M";
			array[42, 5] = "否";
			array[43, 0] = "35";
			array[43, 1] = "LOW 25";
			array[43, 2] = "255";
			array[43, 3] = "202";
			array[43, 4] = "248.000M";
			array[43, 5] = "否";
			array[44, 0] = "36";
			array[44, 1] = "LOW 26";
			array[44, 2] = "255";
			array[44, 3] = "202";
			array[44, 4] = "250.000M";
			array[44, 5] = "否";
			array[45, 0] = "37";
			array[45, 1] = "LOW 27";
			array[45, 2] = "255";
			array[45, 3] = "202";
			array[45, 4] = "252.000M";
			array[45, 5] = "否";
			array[46, 0] = "38";
			array[46, 1] = "LOW 28";
			array[46, 2] = "255";
			array[46, 3] = "202";
			array[46, 4] = "254.000M";
			array[46, 5] = "否";
			array[47, 0] = "39";
			array[47, 1] = "LOW 29";
			array[47, 2] = "255";
			array[47, 3] = "202";
			array[47, 4] = "256.000M";
			array[47, 5] = "否";
			array[48, 0] = "40";
			array[48, 1] = "LOW 30";
			array[48, 2] = "255";
			array[48, 3] = "202";
			array[48, 4] = "258.000M";
			array[48, 5] = "否";
			array[49, 0] = "41";
			array[49, 1] = "LOW 31";
			array[49, 2] = "255";
			array[49, 3] = "202";
			array[49, 4] = "260.000M";
			array[49, 5] = "否";
			array[50, 0] = "42";
			array[50, 1] = "MID ";
			array[50, 2] = "255";
			array[50, 3] = "202";
			array[50, 4] = "200.000M";
			array[50, 5] = "否";
			array[51, 0] = "43";
			array[51, 1] = "MID ";
			array[51, 2] = "255";
			array[51, 3] = "202";
			array[51, 4] = "202.000M";
			array[51, 5] = "否";
			array[52, 0] = "44";
			array[52, 1] = "MID ";
			array[52, 2] = "255";
			array[52, 3] = "202";
			array[52, 4] = "204.000M";
			array[52, 5] = "否";
			array[53, 0] = "45";
			array[53, 1] = "MID ";
			array[53, 2] = "255";
			array[53, 3] = "202";
			array[53, 4] = "206.000M";
			array[53, 5] = "否";
			array[54, 0] = "46";
			array[54, 1] = "MID ";
			array[54, 2] = "255";
			array[54, 3] = "202";
			array[54, 4] = "208.000M";
			array[54, 5] = "否";
			array[55, 0] = "47";
			array[55, 1] = "MID ";
			array[55, 2] = "255";
			array[55, 3] = "202";
			array[55, 4] = "210.000M";
			array[55, 5] = "否";
			array[56, 0] = "48";
			array[56, 1] = "MID ";
			array[56, 2] = "255";
			array[56, 3] = "202";
			array[56, 4] = "212.000M";
			array[56, 5] = "否";
			array[57, 0] = "49";
			array[57, 1] = "MID ";
			array[57, 2] = "255";
			array[57, 3] = "202";
			array[57, 4] = "214.000M";
			array[57, 5] = "否";
			array[58, 0] = "50";
			array[58, 1] = "MID ";
			array[58, 2] = "255";
			array[58, 3] = "202";
			array[58, 4] = "216.000M";
			array[58, 5] = "否";
			array[59, 0] = "51";
			array[59, 1] = "MID 1";
			array[59, 2] = "255";
			array[59, 3] = "202";
			array[59, 4] = "218.000M";
			array[59, 5] = "否";
			array[60, 0] = "52";
			array[60, 1] = "MID 1";
			array[60, 2] = "255";
			array[60, 3] = "202";
			array[60, 4] = "220.000M";
			array[60, 5] = "否";
			array[61, 0] = "53";
			array[61, 1] = "MID 1";
			array[61, 2] = "255";
			array[61, 3] = "202";
			array[61, 4] = "222.000M";
			array[61, 5] = "否";
			array[62, 0] = "54";
			array[62, 1] = "MID 1";
			array[62, 2] = "255";
			array[62, 3] = "202";
			array[62, 4] = "224.000M";
			array[62, 5] = "否";
			array[63, 0] = "55";
			array[63, 1] = "MID 1";
			array[63, 2] = "255";
			array[63, 3] = "202";
			array[63, 4] = "226.000M";
			array[63, 5] = "否";
			array[64, 0] = "56";
			array[64, 1] = "MID 1";
			array[64, 2] = "255";
			array[64, 3] = "202";
			array[64, 4] = "228.000M";
			array[64, 5] = "否";
			array[65, 0] = "57";
			array[65, 1] = "MID 1";
			array[65, 2] = "255";
			array[65, 3] = "202";
			array[65, 4] = "230.000M";
			array[65, 5] = "否";
			array[66, 0] = "58";
			array[66, 1] = "MID 1";
			array[66, 2] = "255";
			array[66, 3] = "202";
			array[66, 4] = "232.000M";
			array[66, 5] = "否";
			array[67, 0] = "59";
			array[67, 1] = "MID 1";
			array[67, 2] = "255";
			array[67, 3] = "202";
			array[67, 4] = "234.000M";
			array[67, 5] = "否";
			array[68, 0] = "60";
			array[68, 1] = "MID 1";
			array[68, 2] = "255";
			array[68, 3] = "202";
			array[68, 4] = "236.000M";
			array[68, 5] = "否";
			array[69, 0] = "61";
			array[69, 1] = "MID 2";
			array[69, 2] = "255";
			array[69, 3] = "202";
			array[69, 4] = "238.000M";
			array[69, 5] = "否";
			array[70, 0] = "62";
			array[70, 1] = "MID 2";
			array[70, 2] = "255";
			array[70, 3] = "202";
			array[70, 4] = "240.000M";
			array[70, 5] = "否";
			array[71, 0] = "63";
			array[71, 1] = "MID 2";
			array[71, 2] = "255";
			array[71, 3] = "202";
			array[71, 4] = "242.000M";
			array[71, 5] = "否";
			array[72, 0] = "64";
			array[72, 1] = "MID 2";
			array[72, 2] = "255";
			array[72, 3] = "202";
			array[72, 4] = "244.000M";
			array[72, 5] = "否";
			array[73, 0] = "65";
			array[73, 1] = "MID 2";
			array[73, 2] = "255";
			array[73, 3] = "202";
			array[73, 4] = "246.000M";
			array[73, 5] = "否";
			array[74, 0] = "66";
			array[74, 1] = "MID 2";
			array[74, 2] = "255";
			array[74, 3] = "202";
			array[74, 4] = "248.000M";
			array[74, 5] = "否";
			array[75, 0] = "67";
			array[75, 1] = "MID 2";
			array[75, 2] = "255";
			array[75, 3] = "202";
			array[75, 4] = "250.000M";
			array[75, 5] = "否";
			array[76, 0] = "68";
			array[76, 1] = "MID 2";
			array[76, 2] = "255";
			array[76, 3] = "202";
			array[76, 4] = "252.000M";
			array[76, 5] = "否";
			array[77, 0] = "69";
			array[77, 1] = "MID 2";
			array[77, 2] = "255";
			array[77, 3] = "202";
			array[77, 4] = "254.000M";
			array[77, 5] = "否";
			array[78, 0] = "70";
			array[78, 1] = "MID 2";
			array[78, 2] = "255";
			array[78, 3] = "202";
			array[78, 4] = "256.000M";
			array[78, 5] = "否";
			array[79, 0] = "71";
			array[79, 1] = "MID 3";
			array[79, 2] = "255";
			array[79, 3] = "202";
			array[79, 4] = "258.000M";
			array[79, 5] = "否";
			array[80, 0] = "72";
			array[80, 1] = "MID 3";
			array[80, 2] = "255";
			array[80, 3] = "202";
			array[80, 4] = "260.000M";
			array[80, 5] = "否";
			array[81, 0] = "73";
			array[81, 1] = "HIG 1";
			array[81, 2] = "255";
			array[81, 3] = "202";
			array[81, 4] = "200.000M";
			array[81, 5] = "否";
			array[82, 0] = "74";
			array[82, 1] = "HIG 2";
			array[82, 2] = "255";
			array[82, 3] = "202";
			array[82, 4] = "202.000M";
			array[82, 5] = "否";
			array[83, 0] = "75";
			array[83, 1] = "HIG 3";
			array[83, 2] = "255";
			array[83, 3] = "202";
			array[83, 4] = "204.000M";
			array[83, 5] = "否";
			array[84, 0] = "76";
			array[84, 1] = "HIG 4";
			array[84, 2] = "255";
			array[84, 3] = "202";
			array[84, 4] = "206.000M";
			array[84, 5] = "否";
			array[85, 0] = "77";
			array[85, 1] = "HIG 5";
			array[85, 2] = "255";
			array[85, 3] = "202";
			array[85, 4] = "208.000M";
			array[85, 5] = "否";
			array[86, 0] = "78";
			array[86, 1] = "HIG 6";
			array[86, 2] = "255";
			array[86, 3] = "202";
			array[86, 4] = "210.000M";
			array[86, 5] = "否";
			array[87, 0] = "79";
			array[87, 1] = "HIG 7";
			array[87, 2] = "255";
			array[87, 3] = "202";
			array[87, 4] = "212.000M";
			array[87, 5] = "否";
			array[88, 0] = "80";
			array[88, 1] = "HIG 8";
			array[88, 2] = "255";
			array[88, 3] = "202";
			array[88, 4] = "214.000M";
			array[88, 5] = "否";
			array[89, 0] = "81";
			array[89, 1] = "HIG 9";
			array[89, 2] = "255";
			array[89, 3] = "202";
			array[89, 4] = "216.000M";
			array[89, 5] = "否";
			array[90, 0] = "82";
			array[90, 1] = "HIG 10";
			array[90, 2] = "255";
			array[90, 3] = "202";
			array[90, 4] = "218.000M";
			array[90, 5] = "否";
			array[91, 0] = "83";
			array[91, 1] = "HIG 11";
			array[91, 2] = "255";
			array[91, 3] = "202";
			array[91, 4] = "220.000M";
			array[91, 5] = "否";
			array[92, 0] = "84";
			array[92, 1] = "HIG 12";
			array[92, 2] = "255";
			array[92, 3] = "202";
			array[92, 4] = "222.000M";
			array[92, 5] = "否";
			array[93, 0] = "85";
			array[93, 1] = "HIG 13";
			array[93, 2] = "255";
			array[93, 3] = "202";
			array[93, 4] = "224.000M";
			array[93, 5] = "否";
			array[94, 0] = "86";
			array[94, 1] = "HIG 14";
			array[94, 2] = "255";
			array[94, 3] = "202";
			array[94, 4] = "226.000M";
			array[94, 5] = "否";
			array[95, 0] = "87";
			array[95, 1] = "HIG 15";
			array[95, 2] = "255";
			array[95, 3] = "202";
			array[95, 4] = "228.000M";
			array[95, 5] = "否";
			array[96, 0] = "88";
			array[96, 1] = "HIG 16";
			array[96, 2] = "255";
			array[96, 3] = "202";
			array[96, 4] = "230.000M";
			array[96, 5] = "否";
			array[97, 0] = "89";
			array[97, 1] = "HIG 17";
			array[97, 2] = "255";
			array[97, 3] = "202";
			array[97, 4] = "232.000M";
			array[97, 5] = "否";
			array[98, 0] = "90";
			array[98, 1] = "HIG 18";
			array[98, 2] = "255";
			array[98, 3] = "202";
			array[98, 4] = "234.000M";
			array[98, 5] = "否";
			array[99, 0] = "91";
			array[99, 1] = "HIG 19";
			array[99, 2] = "255";
			array[99, 3] = "202";
			array[99, 4] = "236.000M";
			array[99, 5] = "否";
			array[100, 0] = "92";
			array[100, 1] = "HIG 20";
			array[100, 2] = "255";
			array[100, 3] = "202";
			array[100, 4] = "238.000M";
			array[100, 5] = "否";
			array[101, 0] = "93";
			array[101, 1] = "HIG 21";
			array[101, 2] = "255";
			array[101, 3] = "202";
			array[101, 4] = "240.000M";
			array[101, 5] = "否";
			array[102, 0] = "94";
			array[102, 1] = "HIG 22";
			array[102, 2] = "255";
			array[102, 3] = "202";
			array[102, 4] = "242.000M";
			array[102, 5] = "否";
			array[103, 0] = "95";
			array[103, 1] = "HIG 23";
			array[103, 2] = "255";
			array[103, 3] = "202";
			array[103, 4] = "244.000M";
			array[103, 5] = "否";
			array[104, 0] = "96";
			array[104, 1] = "HIG 24";
			array[104, 2] = "255";
			array[104, 3] = "202";
			array[104, 4] = "246.000M";
			array[104, 5] = "否";
			array[105, 0] = "97";
			array[105, 1] = "HIG 25";
			array[105, 2] = "255";
			array[105, 3] = "202";
			array[105, 4] = "248.000M";
			array[105, 5] = "否";
			array[106, 0] = "98";
			array[106, 1] = "HIG 26";
			array[106, 2] = "255";
			array[106, 3] = "202";
			array[106, 4] = "250.000M";
			array[106, 5] = "否";
			array[107, 0] = "99";
			array[107, 1] = "HIG 27";
			array[107, 2] = "255";
			array[107, 3] = "202";
			array[107, 4] = "252.000M";
			array[107, 5] = "否";
			array[108, 0] = "100";
			array[108, 1] = "HIG 28";
			array[108, 2] = "255";
			array[108, 3] = "202";
			array[108, 4] = "254.000M";
			array[108, 5] = "否";
			array[109, 0] = "101";
			array[109, 1] = "HIG 29";
			array[109, 2] = "255";
			array[109, 3] = "202";
			array[109, 4] = "256.000M";
			array[109, 5] = "否";
			array[110, 0] = "102";
			array[110, 1] = "HIG 30";
			array[110, 2] = "255";
			array[110, 3] = "202";
			array[110, 4] = "258.000M";
			array[110, 5] = "否";
			array[111, 0] = "103";
			array[111, 1] = "HIG 31";
			array[111, 2] = "255";
			array[111, 3] = "202";
			array[111, 4] = "260.000M";
			array[111, 5] = "否";
			array[112, 0] = "104";
			array[112, 1] = "DEV 1";
			array[112, 2] = "255";
			array[112, 3] = "202";
			array[112, 4] = "200.000M";
			array[112, 5] = "否";
			array[113, 0] = "105";
			array[113, 1] = "DEV 2";
			array[113, 2] = "255";
			array[113, 3] = "202";
			array[113, 4] = "220.000M";
			array[113, 5] = "否";
			array[114, 0] = "106";
			array[114, 1] = "DEV 3";
			array[114, 2] = "255";
			array[114, 3] = "202";
			array[114, 4] = "240.000M";
			array[114, 5] = "否";
			array[115, 0] = "107";
			array[115, 1] = "DEV 4";
			array[115, 2] = "255";
			array[115, 3] = "202";
			array[115, 4] = "260.000M";
			array[115, 5] = "否";
			array[116, 0] = "108";
			array[116, 1] = "DCS 023N_1";
			array[116, 2] = "255";
			array[116, 3] = "202";
			array[116, 4] = "200.000M";
			array[116, 5] = "否";
			array[117, 0] = "109";
			array[117, 1] = "DCS 023N_2";
			array[117, 2] = "255";
			array[117, 3] = "202";
			array[117, 4] = "220.000M";
			array[117, 5] = "否";
			array[118, 0] = "110";
			array[118, 1] = "DCS 023N_3";
			array[118, 2] = "255";
			array[118, 3] = "202";
			array[118, 4] = "240.000M";
			array[118, 5] = "否";
			array[119, 0] = "111";
			array[119, 1] = "DCS 023N_4";
			array[119, 2] = "255";
			array[119, 3] = "202";
			array[119, 4] = "260.000M";
			array[119, 5] = "否";
			array[120, 0] = "112";
			array[120, 1] = "CTC1 62.5HZ";
			array[120, 2] = "255";
			array[120, 3] = "202";
			array[120, 4] = "200.000M";
			array[120, 5] = "否";
			array[121, 0] = "113";
			array[121, 1] = "CTC2 62.5HZ";
			array[121, 2] = "255";
			array[121, 3] = "202";
			array[121, 4] = "220.000M";
			array[121, 5] = "否";
			array[122, 0] = "114";
			array[122, 1] = "CTC3 62.5HZ";
			array[122, 2] = "255";
			array[122, 3] = "202";
			array[122, 4] = "240.000M";
			array[122, 5] = "否";
			array[123, 0] = "115";
			array[123, 1] = "CTC4 62.5HZ";
			array[123, 2] = "255";
			array[123, 3] = "202";
			array[123, 4] = "260.000M";
			array[123, 5] = "否";
			array[124, 0] = "116";
			array[124, 1] = "CTC1 91.5HZ";
			array[124, 2] = "255";
			array[124, 3] = "202";
			array[124, 4] = "200.000M";
			array[124, 5] = "否";
			array[125, 0] = "117";
			array[125, 1] = "CTC2 91.5HZ";
			array[125, 2] = "255";
			array[125, 3] = "202";
			array[125, 4] = "220.000M";
			array[125, 5] = "否";
			array[126, 0] = "118";
			array[126, 1] = "CTC3 91.5HZ";
			array[126, 2] = "255";
			array[126, 3] = "202";
			array[126, 4] = "240.000M";
			array[126, 5] = "否";
			array[127, 0] = "119";
			array[127, 1] = "CTC4 91.5HZ";
			array[127, 2] = "255";
			array[127, 3] = "202";
			array[127, 4] = "260.000M";
			array[127, 5] = "否";
			array[128, 0] = "120";
			array[128, 1] = "CTC1 151.4HZ";
			array[128, 2] = "255";
			array[128, 3] = "202";
			array[128, 4] = "200.000M";
			array[128, 5] = "否";
			array[129, 0] = "121";
			array[129, 1] = "CTC2 151.4HZ";
			array[129, 2] = "255";
			array[129, 3] = "202";
			array[129, 4] = "220.000M";
			array[129, 5] = "否";
			array[130, 0] = "122";
			array[130, 1] = "CTC3 151.4HZ";
			array[130, 2] = "255";
			array[130, 3] = "202";
			array[130, 4] = "240.000M";
			array[130, 5] = "否";
			array[131, 0] = "123";
			array[131, 1] = "CTC4 151.4HZ";
			array[131, 2] = "255";
			array[131, 3] = "202";
			array[131, 4] = "260.000M";
			array[131, 5] = "否";
			array[132, 0] = "124";
			array[132, 1] = "CTC1 192.8HZ";
			array[132, 2] = "255";
			array[132, 3] = "202";
			array[132, 4] = "200.000M";
			array[132, 5] = "否";
			array[133, 0] = "125";
			array[133, 1] = "CTC2 192.8HZ";
			array[133, 2] = "255";
			array[133, 3] = "202";
			array[133, 4] = "220.000M";
			array[133, 5] = "否";
			array[134, 0] = "126";
			array[134, 1] = "CTC3 192.8HZ";
			array[134, 2] = "255";
			array[134, 3] = "202";
			array[134, 4] = "240.000M";
			array[134, 5] = "否";
			array[135, 0] = "127";
			array[135, 1] = "CTC4 192.8HZ";
			array[135, 2] = "255";
			array[135, 3] = "202";
			array[135, 4] = "260.000M";
			array[135, 5] = "否";
			array[136, 0] = "128";
			array[136, 1] = "CTC1 254.1HZ";
			array[136, 2] = "255";
			array[136, 3] = "202";
			array[136, 4] = "200.000M";
			array[136, 5] = "否";
			array[137, 0] = "129";
			array[137, 1] = "CTC2 254.1HZ";
			array[137, 2] = "255";
			array[137, 3] = "202";
			array[137, 4] = "220.000M";
			array[137, 5] = "否";
			array[138, 0] = "130";
			array[138, 1] = "CTC3 254.1HZ";
			array[138, 2] = "255";
			array[138, 3] = "202";
			array[138, 4] = "240.000M";
			array[138, 5] = "否";
			array[139, 0] = "131";
			array[139, 1] = "CTC4 254.1HZ";
			array[139, 2] = "255";
			array[139, 3] = "202";
			array[139, 4] = "260.000M";
			array[139, 5] = "否";
			array[140, 0] = "132";
			array[140, 1] = "DTMF DVE 1";
			array[140, 2] = "255";
			array[140, 3] = "202";
			array[140, 4] = "200.000M";
			array[140, 5] = "否";
			array[141, 0] = "133";
			array[141, 1] = "DTMF DVE 2";
			array[141, 2] = "255";
			array[141, 3] = "202";
			array[141, 4] = "220.000M";
			array[141, 5] = "否";
			array[142, 0] = "134";
			array[142, 1] = "DTMF DVE 3";
			array[142, 2] = "255";
			array[142, 3] = "202";
			array[142, 4] = "240.000M";
			array[142, 5] = "否";
			array[143, 0] = "135";
			array[143, 1] = "DTMF DVE 4";
			array[143, 2] = "255";
			array[143, 3] = "202";
			array[143, 4] = "260.000M";
			array[143, 5] = "否";
			array[144, 0] = "136";
			array[144, 1] = "1750 DVE 1";
			array[144, 2] = "255";
			array[144, 3] = "202";
			array[144, 4] = "200.000M";
			array[144, 5] = "否";
			array[145, 0] = "137";
			array[145, 1] = "1750 DVE 2";
			array[145, 2] = "255";
			array[145, 3] = "202";
			array[145, 4] = "220.000M";
			array[145, 5] = "否";
			array[146, 0] = "138";
			array[146, 1] = "1750 DVE 3";
			array[146, 2] = "255";
			array[146, 3] = "202";
			array[146, 4] = "240.000M";
			array[146, 5] = "否";
			array[147, 0] = "139";
			array[147, 1] = "1750 DVE 4";
			array[147, 2] = "255";
			array[147, 3] = "202";
			array[147, 4] = "260.000M";
			array[147, 5] = "否";
			array[148, 0] = "140";
			array[148, 1] = "NAR SQL";
			array[148, 2] = "255";
			array[148, 3] = "202";
			array[148, 4] = "154.025M";
			array[148, 5] = "否";
			this.ConStrTable22 = array;
			array = new string[149, 6];
			array[0, 0] = "1";
			array[0, 1] = "接收灵敏度1";
			array[0, 2] = "255";
			array[0, 3] = "202";
			array[0, 4] = "220.025M";
			array[0, 5] = "否";
			array[1, 0] = "2";
			array[1, 1] = "接收灵敏度2";
			array[1, 2] = "255";
			array[1, 3] = "202";
			array[1, 4] = "225.525M";
			array[1, 5] = "否";
			array[2, 0] = "3";
			array[2, 1] = "接收灵敏度3";
			array[2, 2] = "255";
			array[2, 3] = "202";
			array[2, 4] = "230.025M";
			array[2, 5] = "否";
			array[3, 0] = "4";
			array[3, 1] = "接收灵敏度4";
			array[3, 2] = "255";
			array[3, 3] = "202";
			array[3, 4] = "235.525M";
			array[3, 5] = "否";
			array[4, 0] = "5";
			array[4, 1] = "接收灵敏度5";
			array[4, 2] = "255";
			array[4, 3] = "202";
			array[4, 4] = "240.025M";
			array[4, 5] = "否";
			array[5, 0] = "6";
			array[5, 1] = "接收灵敏度6";
			array[5, 2] = "255";
			array[5, 3] = "202";
			array[5, 4] = "245.525M";
			array[5, 5] = "否";
			array[6, 0] = "7";
			array[6, 1] = "接收灵敏度7";
			array[6, 2] = "255";
			array[6, 3] = "202";
			array[6, 4] = "250.025M";
			array[6, 5] = "否";
			array[7, 0] = "8";
			array[7, 1] = "接收灵敏度8";
			array[7, 2] = "255";
			array[7, 3] = "202";
			array[7, 4] = "255.525M";
			array[7, 5] = "否";
			array[8, 0] = "9";
			array[8, 1] = "接收灵敏度9";
			array[8, 2] = "255";
			array[8, 3] = "202";
			array[8, 4] = "259.975M";
			array[8, 5] = "否";
			array[9, 0] = "10";
			array[9, 1] = "1级静噪1";
			array[9, 2] = "255";
			array[9, 3] = "202";
			array[9, 4] = "200.025M";
			array[9, 5] = "否";
			array[10, 0] = "11";
			array[10, 1] = "1级静噪2";
			array[10, 2] = "255";
			array[10, 3] = "202";
			array[10, 4] = "220.025M";
			array[10, 5] = "否";
			array[11, 0] = "12";
			array[11, 1] = "1级静噪3";
			array[11, 2] = "255";
			array[11, 3] = "202";
			array[11, 4] = "240.025M";
			array[11, 5] = "否";
			array[12, 0] = "13";
			array[12, 1] = "1级静噪4";
			array[12, 2] = "255";
			array[12, 3] = "202";
			array[12, 4] = "259.975M";
			array[12, 5] = "否";
			array[13, 0] = "14";
			array[13, 1] = "9级静噪1";
			array[13, 2] = "255";
			array[13, 3] = "202";
			array[13, 4] = "200.025M";
			array[13, 5] = "否";
			array[14, 0] = "15";
			array[14, 1] = "9级静噪2";
			array[14, 2] = "255";
			array[14, 3] = "202";
			array[14, 4] = "220.025M";
			array[14, 5] = "否";
			array[15, 0] = "16";
			array[15, 1] = "9级静噪3";
			array[15, 2] = "255";
			array[15, 3] = "202";
			array[15, 4] = "240.025M";
			array[15, 5] = "否";
			array[16, 0] = "17";
			array[16, 1] = "9级静噪4";
			array[16, 2] = "255";
			array[16, 3] = "202";
			array[16, 4] = "259.975M";
			array[16, 5] = "否";
			array[17, 0] = "18";
			array[17, 1] = "1格场强指示";
			array[17, 2] = "255";
			array[17, 3] = "202";
			array[17, 4] = "220.025M";
			array[17, 5] = "是";
			array[18, 0] = "19";
			array[18, 1] = "满格场强指示";
			array[18, 2] = "255";
			array[18, 3] = "202";
			array[18, 4] = "220.025M";
			array[18, 5] = "是";
			array[19, 0] = "20";
			array[19, 1] = "低功率1";
			array[19, 2] = "255";
			array[19, 3] = "202";
			array[19, 4] = "200.000M";
			array[19, 5] = "否";
			array[20, 0] = "21";
			array[20, 1] = "低功率2";
			array[20, 2] = "255";
			array[20, 3] = "202";
			array[20, 4] = "202.000M";
			array[20, 5] = "否";
			array[21, 0] = "22";
			array[21, 1] = "低功率3";
			array[21, 2] = "255";
			array[21, 3] = "202";
			array[21, 4] = "204.000M";
			array[21, 5] = "否";
			array[22, 0] = "23";
			array[22, 1] = "低功率4";
			array[22, 2] = "255";
			array[22, 3] = "202";
			array[22, 4] = "206.000M";
			array[22, 5] = "否";
			array[23, 0] = "24";
			array[23, 1] = "低功率5";
			array[23, 2] = "255";
			array[23, 3] = "202";
			array[23, 4] = "208.000M";
			array[23, 5] = "否";
			array[24, 0] = "25";
			array[24, 1] = "低功率6";
			array[24, 2] = "255";
			array[24, 3] = "202";
			array[24, 4] = "210.000M";
			array[24, 5] = "否";
			array[25, 0] = "26";
			array[25, 1] = "低功率7";
			array[25, 2] = "255";
			array[25, 3] = "202";
			array[25, 4] = "212.000M";
			array[25, 5] = "否";
			array[26, 0] = "27";
			array[26, 1] = "低功率8";
			array[26, 2] = "255";
			array[26, 3] = "202";
			array[26, 4] = "214.000M";
			array[26, 5] = "否";
			array[27, 0] = "28";
			array[27, 1] = "低功率9";
			array[27, 2] = "255";
			array[27, 3] = "202";
			array[27, 4] = "216.000M";
			array[27, 5] = "否";
			array[28, 0] = "29";
			array[28, 1] = "低功率10";
			array[28, 2] = "255";
			array[28, 3] = "202";
			array[28, 4] = "218.000M";
			array[28, 5] = "否";
			array[29, 0] = "30";
			array[29, 1] = "低功率11";
			array[29, 2] = "255";
			array[29, 3] = "202";
			array[29, 4] = "220.000M";
			array[29, 5] = "否";
			array[30, 0] = "31";
			array[30, 1] = "低功率12";
			array[30, 2] = "255";
			array[30, 3] = "202";
			array[30, 4] = "222.000M";
			array[30, 5] = "否";
			array[31, 0] = "32";
			array[31, 1] = "低功率13";
			array[31, 2] = "255";
			array[31, 3] = "202";
			array[31, 4] = "224.000M";
			array[31, 5] = "否";
			array[32, 0] = "33";
			array[32, 1] = "低功率14";
			array[32, 2] = "255";
			array[32, 3] = "202";
			array[32, 4] = "226.000M";
			array[32, 5] = "否";
			array[33, 0] = "34";
			array[33, 1] = "低功率15";
			array[33, 2] = "255";
			array[33, 3] = "202";
			array[33, 4] = "228.000M";
			array[33, 5] = "否";
			array[34, 0] = "35";
			array[34, 1] = "低功率16";
			array[34, 2] = "255";
			array[34, 3] = "202";
			array[34, 4] = "230.000M";
			array[34, 5] = "否";
			array[35, 0] = "36";
			array[35, 1] = "低功率17";
			array[35, 2] = "255";
			array[35, 3] = "202";
			array[35, 4] = "232.000M";
			array[35, 5] = "否";
			array[36, 0] = "37";
			array[36, 1] = "低功率18";
			array[36, 2] = "255";
			array[36, 3] = "202";
			array[36, 4] = "234.000M";
			array[36, 5] = "否";
			array[37, 0] = "38";
			array[37, 1] = "低功率19";
			array[37, 2] = "255";
			array[37, 3] = "202";
			array[37, 4] = "236.000M";
			array[37, 5] = "否";
			array[38, 0] = "39";
			array[38, 1] = "低功率20";
			array[38, 2] = "255";
			array[38, 3] = "202";
			array[38, 4] = "238.000M";
			array[38, 5] = "否";
			array[39, 0] = "40";
			array[39, 1] = "低功率21";
			array[39, 2] = "255";
			array[39, 3] = "202";
			array[39, 4] = "240.000M";
			array[39, 5] = "否";
			array[40, 0] = "41";
			array[40, 1] = "低功率22";
			array[40, 2] = "255";
			array[40, 3] = "202";
			array[40, 4] = "242.000M";
			array[40, 5] = "否";
			array[41, 0] = "42";
			array[41, 1] = "低功率23";
			array[41, 2] = "255";
			array[41, 3] = "202";
			array[41, 4] = "244.000M";
			array[41, 5] = "否";
			array[42, 0] = "43";
			array[42, 1] = "低功率24";
			array[42, 2] = "255";
			array[42, 3] = "202";
			array[42, 4] = "246.000M";
			array[42, 5] = "否";
			array[43, 0] = "44";
			array[43, 1] = "低功率25";
			array[43, 2] = "255";
			array[43, 3] = "202";
			array[43, 4] = "248.000M";
			array[43, 5] = "否";
			array[44, 0] = "45";
			array[44, 1] = "低功率26";
			array[44, 2] = "255";
			array[44, 3] = "202";
			array[44, 4] = "250.000M";
			array[44, 5] = "否";
			array[45, 0] = "46";
			array[45, 1] = "低功率27";
			array[45, 2] = "255";
			array[45, 3] = "202";
			array[45, 4] = "252.000M";
			array[45, 5] = "否";
			array[46, 0] = "47";
			array[46, 1] = "低功率28";
			array[46, 2] = "255";
			array[46, 3] = "202";
			array[46, 4] = "254.000M";
			array[46, 5] = "否";
			array[47, 0] = "48";
			array[47, 1] = "低功率29";
			array[47, 2] = "255";
			array[47, 3] = "202";
			array[47, 4] = "256.000M";
			array[47, 5] = "否";
			array[48, 0] = "49";
			array[48, 1] = "低功率30";
			array[48, 2] = "255";
			array[48, 3] = "202";
			array[48, 4] = "258.000M";
			array[48, 5] = "否";
			array[49, 0] = "50";
			array[49, 1] = "低功率31";
			array[49, 2] = "255";
			array[49, 3] = "202";
			array[49, 4] = "260.000M";
			array[49, 5] = "否";
			array[50, 0] = "51";
			array[50, 1] = "中功率1";
			array[50, 2] = "255";
			array[50, 3] = "202";
			array[50, 4] = "200.000M";
			array[50, 5] = "否";
			array[51, 0] = "52";
			array[51, 1] = "中功率2";
			array[51, 2] = "255";
			array[51, 3] = "202";
			array[51, 4] = "202.000M";
			array[51, 5] = "否";
			array[52, 0] = "53";
			array[52, 1] = "中功率3";
			array[52, 2] = "255";
			array[52, 3] = "202";
			array[52, 4] = "204.000M";
			array[52, 5] = "否";
			array[53, 0] = "54";
			array[53, 1] = "中功率4";
			array[53, 2] = "255";
			array[53, 3] = "202";
			array[53, 4] = "206.000M";
			array[53, 5] = "否";
			array[54, 0] = "55";
			array[54, 1] = "中功率5";
			array[54, 2] = "255";
			array[54, 3] = "202";
			array[54, 4] = "208.000M";
			array[54, 5] = "否";
			array[55, 0] = "56";
			array[55, 1] = "中功率6";
			array[55, 2] = "255";
			array[55, 3] = "202";
			array[55, 4] = "210.000M";
			array[55, 5] = "否";
			array[56, 0] = "57";
			array[56, 1] = "中功率7";
			array[56, 2] = "255";
			array[56, 3] = "202";
			array[56, 4] = "212.000M";
			array[56, 5] = "否";
			array[57, 0] = "58";
			array[57, 1] = "中功率8";
			array[57, 2] = "255";
			array[57, 3] = "202";
			array[57, 4] = "214.000M";
			array[57, 5] = "否";
			array[58, 0] = "59";
			array[58, 1] = "中功率9";
			array[58, 2] = "255";
			array[58, 3] = "202";
			array[58, 4] = "216.000M";
			array[58, 5] = "否";
			array[59, 0] = "60";
			array[59, 1] = "中功率10";
			array[59, 2] = "255";
			array[59, 3] = "202";
			array[59, 4] = "218.000M";
			array[59, 5] = "否";
			array[60, 0] = "61";
			array[60, 1] = "中功率11";
			array[60, 2] = "255";
			array[60, 3] = "202";
			array[60, 4] = "220.000M";
			array[60, 5] = "否";
			array[61, 0] = "62";
			array[61, 1] = "中功率12";
			array[61, 2] = "255";
			array[61, 3] = "202";
			array[61, 4] = "222.000M";
			array[61, 5] = "否";
			array[62, 0] = "63";
			array[62, 1] = "中功率13";
			array[62, 2] = "255";
			array[62, 3] = "202";
			array[62, 4] = "224.000M";
			array[62, 5] = "否";
			array[63, 0] = "64";
			array[63, 1] = "中功率14";
			array[63, 2] = "255";
			array[63, 3] = "202";
			array[63, 4] = "226.000M";
			array[63, 5] = "否";
			array[64, 0] = "65";
			array[64, 1] = "中功率15";
			array[64, 2] = "255";
			array[64, 3] = "202";
			array[64, 4] = "228.000M";
			array[64, 5] = "否";
			array[65, 0] = "66";
			array[65, 1] = "中功率16";
			array[65, 2] = "255";
			array[65, 3] = "202";
			array[65, 4] = "230.000M";
			array[65, 5] = "否";
			array[66, 0] = "67";
			array[66, 1] = "中功率17";
			array[66, 2] = "255";
			array[66, 3] = "202";
			array[66, 4] = "232.000M";
			array[66, 5] = "否";
			array[67, 0] = "68";
			array[67, 1] = "中功率18";
			array[67, 2] = "255";
			array[67, 3] = "202";
			array[67, 4] = "234.000M";
			array[67, 5] = "否";
			array[68, 0] = "69";
			array[68, 1] = "中功率19";
			array[68, 2] = "255";
			array[68, 3] = "202";
			array[68, 4] = "236.000M";
			array[68, 5] = "否";
			array[69, 0] = "70";
			array[69, 1] = "中功率20";
			array[69, 2] = "255";
			array[69, 3] = "202";
			array[69, 4] = "238.000M";
			array[69, 5] = "否";
			array[70, 0] = "71";
			array[70, 1] = "中功率21";
			array[70, 2] = "255";
			array[70, 3] = "202";
			array[70, 4] = "240.000M";
			array[70, 5] = "否";
			array[71, 0] = "72";
			array[71, 1] = "中功率22";
			array[71, 2] = "255";
			array[71, 3] = "202";
			array[71, 4] = "242.000M";
			array[71, 5] = "否";
			array[72, 0] = "73";
			array[72, 1] = "中功率23";
			array[72, 2] = "255";
			array[72, 3] = "202";
			array[72, 4] = "244.000M";
			array[72, 5] = "否";
			array[73, 0] = "74";
			array[73, 1] = "中功率24";
			array[73, 2] = "255";
			array[73, 3] = "202";
			array[73, 4] = "246.000M";
			array[73, 5] = "否";
			array[74, 0] = "75";
			array[74, 1] = "中功率25";
			array[74, 2] = "255";
			array[74, 3] = "202";
			array[74, 4] = "248.000M";
			array[74, 5] = "否";
			array[75, 0] = "76";
			array[75, 1] = "中功率26";
			array[75, 2] = "255";
			array[75, 3] = "202";
			array[75, 4] = "250.000M";
			array[75, 5] = "否";
			array[76, 0] = "77";
			array[76, 1] = "中功率27";
			array[76, 2] = "255";
			array[76, 3] = "202";
			array[76, 4] = "252.000M";
			array[76, 5] = "否";
			array[77, 0] = "78";
			array[77, 1] = "中功率28";
			array[77, 2] = "255";
			array[77, 3] = "202";
			array[77, 4] = "254.000M";
			array[77, 5] = "否";
			array[78, 0] = "79";
			array[78, 1] = "中功率29";
			array[78, 2] = "255";
			array[78, 3] = "202";
			array[78, 4] = "256.000M";
			array[78, 5] = "否";
			array[79, 0] = "80";
			array[79, 1] = "中功率30";
			array[79, 2] = "255";
			array[79, 3] = "202";
			array[79, 4] = "258.000M";
			array[79, 5] = "否";
			array[80, 0] = "81";
			array[80, 1] = "中功率31";
			array[80, 2] = "255";
			array[80, 3] = "202";
			array[80, 4] = "260.000M";
			array[80, 5] = "否";
			array[81, 0] = "82";
			array[81, 1] = "高功率1";
			array[81, 2] = "255";
			array[81, 3] = "202";
			array[81, 4] = "200.000M";
			array[81, 5] = "否";
			array[82, 0] = "83";
			array[82, 1] = "高功率2";
			array[82, 2] = "255";
			array[82, 3] = "202";
			array[82, 4] = "202.000M";
			array[82, 5] = "否";
			array[83, 0] = "84";
			array[83, 1] = "高功率3";
			array[83, 2] = "255";
			array[83, 3] = "202";
			array[83, 4] = "204.000M";
			array[83, 5] = "否";
			array[84, 0] = "85";
			array[84, 1] = "高功率4";
			array[84, 2] = "255";
			array[84, 3] = "202";
			array[84, 4] = "206.000M";
			array[84, 5] = "否";
			array[85, 0] = "86";
			array[85, 1] = "高功率5";
			array[85, 2] = "255";
			array[85, 3] = "202";
			array[85, 4] = "208.000M";
			array[85, 5] = "否";
			array[86, 0] = "87";
			array[86, 1] = "高功率6";
			array[86, 2] = "255";
			array[86, 3] = "202";
			array[86, 4] = "210.000M";
			array[86, 5] = "否";
			array[87, 0] = "88";
			array[87, 1] = "高功率7";
			array[87, 2] = "255";
			array[87, 3] = "202";
			array[87, 4] = "212.000M";
			array[87, 5] = "否";
			array[88, 0] = "89";
			array[88, 1] = "高功率8";
			array[88, 2] = "255";
			array[88, 3] = "202";
			array[88, 4] = "214.000M";
			array[88, 5] = "否";
			array[89, 0] = "90";
			array[89, 1] = "高功率9";
			array[89, 2] = "255";
			array[89, 3] = "202";
			array[89, 4] = "216.000M";
			array[89, 5] = "否";
			array[90, 0] = "91";
			array[90, 1] = "高功率10";
			array[90, 2] = "255";
			array[90, 3] = "202";
			array[90, 4] = "218.000M";
			array[90, 5] = "否";
			array[91, 0] = "92";
			array[91, 1] = "高功率11";
			array[91, 2] = "255";
			array[91, 3] = "202";
			array[91, 4] = "220.000M";
			array[91, 5] = "否";
			array[92, 0] = "93";
			array[92, 1] = "高功率12";
			array[92, 2] = "255";
			array[92, 3] = "202";
			array[92, 4] = "222.000M";
			array[92, 5] = "否";
			array[93, 0] = "94";
			array[93, 1] = "高功率13";
			array[93, 2] = "255";
			array[93, 3] = "202";
			array[93, 4] = "224.000M";
			array[93, 5] = "否";
			array[94, 0] = "95";
			array[94, 1] = "高功率14";
			array[94, 2] = "255";
			array[94, 3] = "202";
			array[94, 4] = "226.000M";
			array[94, 5] = "否";
			array[95, 0] = "96";
			array[95, 1] = "高功率15";
			array[95, 2] = "255";
			array[95, 3] = "202";
			array[95, 4] = "228.000M";
			array[95, 5] = "否";
			array[96, 0] = "97";
			array[96, 1] = "高功率16";
			array[96, 2] = "255";
			array[96, 3] = "202";
			array[96, 4] = "230.000M";
			array[96, 5] = "否";
			array[97, 0] = "98";
			array[97, 1] = "高功率17";
			array[97, 2] = "255";
			array[97, 3] = "202";
			array[97, 4] = "232.000M";
			array[97, 5] = "否";
			array[98, 0] = "99";
			array[98, 1] = "高功率18";
			array[98, 2] = "255";
			array[98, 3] = "202";
			array[98, 4] = "234.000M";
			array[98, 5] = "否";
			array[99, 0] = "100";
			array[99, 1] = "高功率19";
			array[99, 2] = "255";
			array[99, 3] = "202";
			array[99, 4] = "236.000M";
			array[99, 5] = "否";
			array[100, 0] = "101";
			array[100, 1] = "高功率20";
			array[100, 2] = "255";
			array[100, 3] = "202";
			array[100, 4] = "238.000M";
			array[100, 5] = "否";
			array[101, 0] = "102";
			array[101, 1] = "高功率21";
			array[101, 2] = "255";
			array[101, 3] = "202";
			array[101, 4] = "240.000M";
			array[101, 5] = "否";
			array[102, 0] = "103";
			array[102, 1] = "高功率22";
			array[102, 2] = "255";
			array[102, 3] = "202";
			array[102, 4] = "242.000M";
			array[102, 5] = "否";
			array[103, 0] = "104";
			array[103, 1] = "高功率23";
			array[103, 2] = "255";
			array[103, 3] = "202";
			array[103, 4] = "244.000M";
			array[103, 5] = "否";
			array[104, 0] = "105";
			array[104, 1] = "高功率24";
			array[104, 2] = "255";
			array[104, 3] = "202";
			array[104, 4] = "246.000M";
			array[104, 5] = "否";
			array[105, 0] = "106";
			array[105, 1] = "高功率25";
			array[105, 2] = "255";
			array[105, 3] = "202";
			array[105, 4] = "248.000M";
			array[105, 5] = "否";
			array[106, 0] = "107";
			array[106, 1] = "高功率26";
			array[106, 2] = "255";
			array[106, 3] = "202";
			array[106, 4] = "250.000M";
			array[106, 5] = "否";
			array[107, 0] = "108";
			array[107, 1] = "高功率27";
			array[107, 2] = "255";
			array[107, 3] = "202";
			array[107, 4] = "252.000M";
			array[107, 5] = "否";
			array[108, 0] = "109";
			array[108, 1] = "高功率28";
			array[108, 2] = "255";
			array[108, 3] = "202";
			array[108, 4] = "254.000M";
			array[108, 5] = "否";
			array[109, 0] = "110";
			array[109, 1] = "高功率29";
			array[109, 2] = "255";
			array[109, 3] = "202";
			array[109, 4] = "256.000M";
			array[109, 5] = "否";
			array[110, 0] = "111";
			array[110, 1] = "高功率30";
			array[110, 2] = "255";
			array[110, 3] = "202";
			array[110, 4] = "258.000M";
			array[110, 5] = "否";
			array[111, 0] = "112";
			array[111, 1] = "高功率31";
			array[111, 2] = "255";
			array[111, 3] = "202";
			array[111, 4] = "260.000M";
			array[111, 5] = "否";
			array[112, 0] = "113";
			array[112, 1] = "发射频偏1";
			array[112, 2] = "255";
			array[112, 3] = "202";
			array[112, 4] = "200.000M";
			array[112, 5] = "否";
			array[113, 0] = "114";
			array[113, 1] = "发射频偏2";
			array[113, 2] = "255";
			array[113, 3] = "202";
			array[113, 4] = "220.000M";
			array[113, 5] = "否";
			array[114, 0] = "115";
			array[114, 1] = "发射频偏3";
			array[114, 2] = "255";
			array[114, 3] = "202";
			array[114, 4] = "240.000M";
			array[114, 5] = "否";
			array[115, 0] = "116";
			array[115, 1] = "发射频偏4";
			array[115, 2] = "255";
			array[115, 3] = "202";
			array[115, 4] = "260.000M";
			array[115, 5] = "否";
			array[116, 0] = "117";
			array[116, 1] = "数字023N_1";
			array[116, 2] = "255";
			array[116, 3] = "202";
			array[116, 4] = "200.000M";
			array[116, 5] = "否";
			array[117, 0] = "118";
			array[117, 1] = "数字023N_2";
			array[117, 2] = "255";
			array[117, 3] = "202";
			array[117, 4] = "220.000M";
			array[117, 5] = "否";
			array[118, 0] = "119";
			array[118, 1] = "数字023N_3";
			array[118, 2] = "255";
			array[118, 3] = "202";
			array[118, 4] = "240.000M";
			array[118, 5] = "否";
			array[119, 0] = "120";
			array[119, 1] = "数字023N_4";
			array[119, 2] = "255";
			array[119, 3] = "202";
			array[119, 4] = "260.000M";
			array[119, 5] = "否";
			array[120, 0] = "121";
			array[120, 1] = "CTC1 62.5HZ";
			array[120, 2] = "255";
			array[120, 3] = "202";
			array[120, 4] = "200.000M";
			array[120, 5] = "否";
			array[121, 0] = "122";
			array[121, 1] = "CTC2 62.5HZ";
			array[121, 2] = "255";
			array[121, 3] = "202";
			array[121, 4] = "220.000M";
			array[121, 5] = "否";
			array[122, 0] = "123";
			array[122, 1] = "CTC3 62.5HZ";
			array[122, 2] = "255";
			array[122, 3] = "202";
			array[122, 4] = "240.000M";
			array[122, 5] = "否";
			array[123, 0] = "124";
			array[123, 1] = "CTC4 62.5HZ";
			array[123, 2] = "255";
			array[123, 3] = "202";
			array[123, 4] = "260.000M";
			array[123, 5] = "否";
			array[124, 0] = "125";
			array[124, 1] = "CTC1 91.5HZ";
			array[124, 2] = "255";
			array[124, 3] = "202";
			array[124, 4] = "200.000M";
			array[124, 5] = "否";
			array[125, 0] = "126";
			array[125, 1] = "CTC2 91.5HZ";
			array[125, 2] = "255";
			array[125, 3] = "202";
			array[125, 4] = "220.000M";
			array[125, 5] = "否";
			array[126, 0] = "127";
			array[126, 1] = "CTC3 91.5HZ";
			array[126, 2] = "255";
			array[126, 3] = "202";
			array[126, 4] = "240.000M";
			array[126, 5] = "否";
			array[127, 0] = "128";
			array[127, 1] = "CTC4 91.5HZ";
			array[127, 2] = "255";
			array[127, 3] = "202";
			array[127, 4] = "260.000M";
			array[127, 5] = "否";
			array[128, 0] = "129";
			array[128, 1] = "CTC1 151.4HZ";
			array[128, 2] = "255";
			array[128, 3] = "202";
			array[128, 4] = "200.000M";
			array[128, 5] = "否";
			array[129, 0] = "130";
			array[129, 1] = "CTC2 151.4HZ";
			array[129, 2] = "255";
			array[129, 3] = "202";
			array[129, 4] = "220.000M";
			array[129, 5] = "否";
			array[130, 0] = "131";
			array[130, 1] = "CTC3 151.4HZ";
			array[130, 2] = "255";
			array[130, 3] = "202";
			array[130, 4] = "240.000M";
			array[130, 5] = "否";
			array[131, 0] = "132";
			array[131, 1] = "CTC4 151.4HZ";
			array[131, 2] = "255";
			array[131, 3] = "202";
			array[131, 4] = "260.000M";
			array[131, 5] = "否";
			array[132, 0] = "133";
			array[132, 1] = "CTC1 192.8HZ";
			array[132, 2] = "255";
			array[132, 3] = "202";
			array[132, 4] = "200.000M";
			array[132, 5] = "否";
			array[133, 0] = "134";
			array[133, 1] = "CTC2 192.8HZ";
			array[133, 2] = "255";
			array[133, 3] = "202";
			array[133, 4] = "220.000M";
			array[133, 5] = "否";
			array[134, 0] = "135";
			array[134, 1] = "CTC3 192.8HZ";
			array[134, 2] = "255";
			array[134, 3] = "202";
			array[134, 4] = "240.000M";
			array[134, 5] = "否";
			array[135, 0] = "136";
			array[135, 1] = "CTC4 192.8HZ";
			array[135, 2] = "255";
			array[135, 3] = "202";
			array[135, 4] = "260.000M";
			array[135, 5] = "否";
			array[136, 0] = "137";
			array[136, 1] = "CTC1 254.1HZ";
			array[136, 2] = "255";
			array[136, 3] = "202";
			array[136, 4] = "200.000M";
			array[136, 5] = "否";
			array[137, 0] = "138";
			array[137, 1] = "CTC2 254.1HZ";
			array[137, 2] = "255";
			array[137, 3] = "202";
			array[137, 4] = "220.000M";
			array[137, 5] = "否";
			array[138, 0] = "139";
			array[138, 1] = "CTC3 254.1HZ";
			array[138, 2] = "255";
			array[138, 3] = "202";
			array[138, 4] = "240.000M";
			array[138, 5] = "否";
			array[139, 0] = "140";
			array[139, 1] = "CTC4 254.1HZ";
			array[139, 2] = "255";
			array[139, 3] = "202";
			array[139, 4] = "260.000M";
			array[139, 5] = "否";
			array[140, 0] = "141";
			array[140, 1] = "DTMF 频偏1";
			array[140, 2] = "255";
			array[140, 3] = "202";
			array[140, 4] = "200.000M";
			array[140, 5] = "否";
			array[141, 0] = "142";
			array[141, 1] = "DTMF 频偏2";
			array[141, 2] = "255";
			array[141, 3] = "202";
			array[141, 4] = "220.000M";
			array[141, 5] = "否";
			array[142, 0] = "143";
			array[142, 1] = "DTMF 频偏3";
			array[142, 2] = "255";
			array[142, 3] = "202";
			array[142, 4] = "240.000M";
			array[142, 5] = "否";
			array[143, 0] = "144";
			array[143, 1] = "DTMF 频偏4";
			array[143, 2] = "255";
			array[143, 3] = "202";
			array[143, 4] = "260.000M";
			array[143, 5] = "否";
			array[144, 0] = "145";
			array[144, 1] = "1750 频偏1";
			array[144, 2] = "255";
			array[144, 3] = "202";
			array[144, 4] = "200.000M";
			array[144, 5] = "否";
			array[145, 0] = "146";
			array[145, 1] = "1750 频偏2";
			array[145, 2] = "255";
			array[145, 3] = "202";
			array[145, 4] = "220.000M";
			array[145, 5] = "否";
			array[146, 0] = "147";
			array[146, 1] = "1750 频偏3";
			array[146, 2] = "255";
			array[146, 3] = "202";
			array[146, 4] = "240.000M";
			array[146, 5] = "否";
			array[147, 0] = "148";
			array[147, 1] = "1750 频偏4";
			array[147, 2] = "255";
			array[147, 3] = "202";
			array[147, 4] = "260.000M";
			array[147, 5] = "否";
			array[148, 0] = "149";
			array[148, 1] = "窄带 静噪";
			array[148, 2] = "255";
			array[148, 3] = "202";
			array[148, 4] = "154.025M";
			array[148, 5] = "否";
			this.ConStrTable2 = array;
			this.ConStrTable2Num = new int[]
			{
				9,
				4,
				4,
				2,
				31,
				31,
				31,
				4,
				4,
				4,
				4,
				4,
				4,
				4,
				4,
				1
			};
			array = new string[276, 6];
			array[0, 0] = "1";
			array[0, 1] = "TUNE 1";
			array[0, 2] = "255";
			array[0, 3] = "202";
			array[0, 4] = "400.025M";
			array[0, 5] = "否";
			array[1, 0] = "2";
			array[1, 1] = "TUNE 2";
			array[1, 2] = "255";
			array[1, 3] = "202";
			array[1, 4] = "410.025M";
			array[1, 5] = "否";
			array[2, 0] = "3";
			array[2, 1] = "TUNE 3";
			array[2, 2] = "255";
			array[2, 3] = "202";
			array[2, 4] = "420.025M";
			array[2, 5] = "否";
			array[3, 0] = "4";
			array[3, 1] = "TUNE 4";
			array[3, 2] = "255";
			array[3, 3] = "202";
			array[3, 4] = "430.025M";
			array[3, 5] = "否";
			array[4, 0] = "5";
			array[4, 1] = "TUNE 5";
			array[4, 2] = "255";
			array[4, 3] = "202";
			array[4, 4] = "440.025M";
			array[4, 5] = "否";
			array[5, 0] = "6";
			array[5, 1] = "TUNE 6";
			array[5, 2] = "255";
			array[5, 3] = "202";
			array[5, 4] = "450.025M";
			array[5, 5] = "否";
			array[6, 0] = "7";
			array[6, 1] = "TUNE 7";
			array[6, 2] = "255";
			array[6, 3] = "202";
			array[6, 4] = "460.025M";
			array[6, 5] = "否";
			array[7, 0] = "8";
			array[7, 1] = "TUNE 8";
			array[7, 2] = "255";
			array[7, 3] = "202";
			array[7, 4] = "470.025M";
			array[7, 5] = "否";
			array[8, 0] = "9";
			array[8, 1] = "TUNE 9";
			array[8, 2] = "255";
			array[8, 3] = "202";
			array[8, 4] = "480.025M";
			array[8, 5] = "否";
			array[9, 0] = "10";
			array[9, 1] = "TUNE 10";
			array[9, 2] = "255";
			array[9, 3] = "202";
			array[9, 4] = "490.025M";
			array[9, 5] = "否";
			array[10, 0] = "11";
			array[10, 1] = "TUNE 11";
			array[10, 2] = "255";
			array[10, 3] = "202";
			array[10, 4] = "500.975M";
			array[10, 5] = "否";
			array[11, 0] = "12";
			array[11, 1] = "TUNE 12";
			array[11, 2] = "255";
			array[11, 3] = "202";
			array[11, 4] = "510.025M";
			array[11, 5] = "否";
			array[12, 0] = "13";
			array[12, 1] = "TUNE 13";
			array[12, 2] = "255";
			array[12, 3] = "202";
			array[12, 4] = "519.975M";
			array[12, 5] = "否";
			array[13, 0] = "14";
			array[13, 1] = "Sql_1 1";
			array[13, 2] = "255";
			array[13, 3] = "202";
			array[13, 4] = "400.025M";
			array[13, 5] = "否";
			array[14, 0] = "15";
			array[14, 1] = "Sql_1 2";
			array[14, 2] = "255";
			array[14, 3] = "202";
			array[14, 4] = "420.025M";
			array[14, 5] = "否";
			array[15, 0] = "16";
			array[15, 1] = "Sql_1 3";
			array[15, 2] = "255";
			array[15, 3] = "202";
			array[15, 4] = "440.025M";
			array[15, 5] = "否";
			array[16, 0] = "17";
			array[16, 1] = "Sql_1 4";
			array[16, 2] = "255";
			array[16, 3] = "202";
			array[16, 4] = "460.025M";
			array[16, 5] = "否";
			array[17, 0] = "18";
			array[17, 1] = "Sql_1 5";
			array[17, 2] = "255";
			array[17, 3] = "202";
			array[17, 4] = "480.025M";
			array[17, 5] = "否";
			array[18, 0] = "19";
			array[18, 1] = "Sql_1 6";
			array[18, 2] = "255";
			array[18, 3] = "202";
			array[18, 4] = "500.025M";
			array[18, 5] = "否";
			array[19, 0] = "20";
			array[19, 1] = "Sql_1 7";
			array[19, 2] = "255";
			array[19, 3] = "202";
			array[19, 4] = "519.975M";
			array[19, 5] = "否";
			array[20, 0] = "21";
			array[20, 1] = "Sql_9 1";
			array[20, 2] = "255";
			array[20, 3] = "202";
			array[20, 4] = "400.025M";
			array[20, 5] = "否";
			array[21, 0] = "22";
			array[21, 1] = "Sql_9 2";
			array[21, 2] = "255";
			array[21, 3] = "202";
			array[21, 4] = "420.025M";
			array[21, 5] = "否";
			array[22, 0] = "23";
			array[22, 1] = "Sql_9 3";
			array[22, 2] = "255";
			array[22, 3] = "202";
			array[22, 4] = "440.025M";
			array[22, 5] = "否";
			array[23, 0] = "24";
			array[23, 1] = "Sql_9 4";
			array[23, 2] = "255";
			array[23, 3] = "202";
			array[23, 4] = "460.025M";
			array[23, 5] = "否";
			array[24, 0] = "25";
			array[24, 1] = "Sql_9 5";
			array[24, 2] = "255";
			array[24, 3] = "202";
			array[24, 4] = "480.025M";
			array[24, 5] = "否";
			array[25, 0] = "26";
			array[25, 1] = "Sql_9 6";
			array[25, 2] = "255";
			array[25, 3] = "202";
			array[25, 4] = "500.025M";
			array[25, 5] = "否";
			array[26, 0] = "27";
			array[26, 1] = "Sql_9 7";
			array[26, 2] = "255";
			array[26, 3] = "202";
			array[26, 4] = "519.975M";
			array[26, 5] = "否";
			array[27, 0] = "28";
			array[27, 1] = "RSSI_1";
			array[27, 2] = "255";
			array[27, 3] = "202";
			array[27, 4] = "420.025M";
			array[27, 5] = "是";
			array[28, 0] = "29";
			array[28, 1] = "RSSI_FULL";
			array[28, 2] = "255";
			array[28, 3] = "202";
			array[28, 4] = "420.025M";
			array[28, 5] = "是";
			array[29, 0] = "30";
			array[29, 1] = "LOW 1";
			array[29, 2] = "255";
			array[29, 3] = "202";
			array[29, 4] = "400.000M";
			array[29, 5] = "否";
			array[30, 0] = "31";
			array[30, 1] = "LOW 2";
			array[30, 2] = "255";
			array[30, 3] = "202";
			array[30, 4] = "402.000M";
			array[30, 5] = "否";
			array[31, 0] = "32";
			array[31, 1] = "LOW 3";
			array[31, 2] = "255";
			array[31, 3] = "202";
			array[31, 4] = "404.000M";
			array[31, 5] = "否";
			array[32, 0] = "33";
			array[32, 1] = "LOW 4";
			array[32, 2] = "255";
			array[32, 3] = "202";
			array[32, 4] = "406.000M";
			array[32, 5] = "否";
			array[33, 0] = "34";
			array[33, 1] = "LOW 5";
			array[33, 2] = "255";
			array[33, 3] = "202";
			array[33, 4] = "408.000M";
			array[33, 5] = "否";
			array[34, 0] = "35";
			array[34, 1] = "LOW 6";
			array[34, 2] = "255";
			array[34, 3] = "202";
			array[34, 4] = "410.000M";
			array[34, 5] = "否";
			array[35, 0] = "36";
			array[35, 1] = "LOW 7";
			array[35, 2] = "255";
			array[35, 3] = "202";
			array[35, 4] = "412.000M";
			array[35, 5] = "否";
			array[36, 0] = "37";
			array[36, 1] = "LOW 8";
			array[36, 2] = "255";
			array[36, 3] = "202";
			array[36, 4] = "414.000M";
			array[36, 5] = "否";
			array[37, 0] = "38";
			array[37, 1] = "LOW 9";
			array[37, 2] = "255";
			array[37, 3] = "202";
			array[37, 4] = "416.000M";
			array[37, 5] = "否";
			array[38, 0] = "39";
			array[38, 1] = "LOW 10";
			array[38, 2] = "255";
			array[38, 3] = "202";
			array[38, 4] = "418.000M";
			array[38, 5] = "否";
			array[39, 0] = "40";
			array[39, 1] = "LOW 11";
			array[39, 2] = "255";
			array[39, 3] = "202";
			array[39, 4] = "420.000M";
			array[39, 5] = "否";
			array[40, 0] = "41";
			array[40, 1] = "LOW 12";
			array[40, 2] = "255";
			array[40, 3] = "202";
			array[40, 4] = "422.000M";
			array[40, 5] = "否";
			array[41, 0] = "42";
			array[41, 1] = "LOW 13";
			array[41, 2] = "255";
			array[41, 3] = "202";
			array[41, 4] = "424.000M";
			array[41, 5] = "否";
			array[42, 0] = "43";
			array[42, 1] = "LOW 14";
			array[42, 2] = "255";
			array[42, 3] = "202";
			array[42, 4] = "426.000M";
			array[42, 5] = "否";
			array[43, 0] = "44";
			array[43, 1] = "LOW 15";
			array[43, 2] = "255";
			array[43, 3] = "202";
			array[43, 4] = "428.000M";
			array[43, 5] = "否";
			array[44, 0] = "45";
			array[44, 1] = "LOW 16";
			array[44, 2] = "255";
			array[44, 3] = "202";
			array[44, 4] = "430.000M";
			array[44, 5] = "否";
			array[45, 0] = "46";
			array[45, 1] = "LOW 17";
			array[45, 2] = "255";
			array[45, 3] = "202";
			array[45, 4] = "432.000M";
			array[45, 5] = "否";
			array[46, 0] = "47";
			array[46, 1] = "LOW 18";
			array[46, 2] = "255";
			array[46, 3] = "202";
			array[46, 4] = "434.000M";
			array[46, 5] = "否";
			array[47, 0] = "48";
			array[47, 1] = "LOW 19";
			array[47, 2] = "255";
			array[47, 3] = "202";
			array[47, 4] = "436.000M";
			array[47, 5] = "否";
			array[48, 0] = "49";
			array[48, 1] = "LOW 20";
			array[48, 2] = "255";
			array[48, 3] = "202";
			array[48, 4] = "438.000M";
			array[48, 5] = "否";
			array[49, 0] = "50";
			array[49, 1] = "LOW 21";
			array[49, 2] = "255";
			array[49, 3] = "202";
			array[49, 4] = "440.000M";
			array[49, 5] = "否";
			array[50, 0] = "51";
			array[50, 1] = "LOW 22";
			array[50, 2] = "255";
			array[50, 3] = "202";
			array[50, 4] = "442.000M";
			array[50, 5] = "否";
			array[51, 0] = "52";
			array[51, 1] = "LOW 23";
			array[51, 2] = "255";
			array[51, 3] = "202";
			array[51, 4] = "444.000M";
			array[51, 5] = "否";
			array[52, 0] = "53";
			array[52, 1] = "LOW 24";
			array[52, 2] = "255";
			array[52, 3] = "202";
			array[52, 4] = "446.000M";
			array[52, 5] = "否";
			array[53, 0] = "54";
			array[53, 1] = "LOW 25";
			array[53, 2] = "255";
			array[53, 3] = "202";
			array[53, 4] = "448.000M";
			array[53, 5] = "否";
			array[54, 0] = "55";
			array[54, 1] = "LOW 26";
			array[54, 2] = "255";
			array[54, 3] = "202";
			array[54, 4] = "450.000M";
			array[54, 5] = "否";
			array[55, 0] = "56";
			array[55, 1] = "LOW 27";
			array[55, 2] = "255";
			array[55, 3] = "202";
			array[55, 4] = "452.000M";
			array[55, 5] = "否";
			array[56, 0] = "57";
			array[56, 1] = "LOW 28";
			array[56, 2] = "255";
			array[56, 3] = "202";
			array[56, 4] = "454.000M";
			array[56, 5] = "否";
			array[57, 0] = "58";
			array[57, 1] = "LOW 29";
			array[57, 2] = "255";
			array[57, 3] = "202";
			array[57, 4] = "456.000M";
			array[57, 5] = "否";
			array[58, 0] = "59";
			array[58, 1] = "LOW 30";
			array[58, 2] = "255";
			array[58, 3] = "202";
			array[58, 4] = "458.000M";
			array[58, 5] = "否";
			array[59, 0] = "60";
			array[59, 1] = "LOW 31";
			array[59, 2] = "255";
			array[59, 3] = "202";
			array[59, 4] = "460.000M";
			array[59, 5] = "否";
			array[60, 0] = "61";
			array[60, 1] = "LOW 32";
			array[60, 2] = "255";
			array[60, 3] = "202";
			array[60, 4] = "462.000M";
			array[60, 5] = "否";
			array[61, 0] = "62";
			array[61, 1] = "LOW 33";
			array[61, 2] = "255";
			array[61, 3] = "202";
			array[61, 4] = "464.000M";
			array[61, 5] = "否";
			array[62, 0] = "63";
			array[62, 1] = "LOW 34";
			array[62, 2] = "255";
			array[62, 3] = "202";
			array[62, 4] = "466.000M";
			array[62, 5] = "否";
			array[63, 0] = "64";
			array[63, 1] = "LOW 35";
			array[63, 2] = "255";
			array[63, 3] = "202";
			array[63, 4] = "468.000M";
			array[63, 5] = "否";
			array[64, 0] = "65";
			array[64, 1] = "LOW 36";
			array[64, 2] = "255";
			array[64, 3] = "202";
			array[64, 4] = "470.000M";
			array[64, 5] = "否";
			array[65, 0] = "66";
			array[65, 1] = "LOW 37";
			array[65, 2] = "255";
			array[65, 3] = "202";
			array[65, 4] = "472.000M";
			array[65, 5] = "否";
			array[66, 0] = "67";
			array[66, 1] = "LOW 38";
			array[66, 2] = "255";
			array[66, 3] = "202";
			array[66, 4] = "474.000M";
			array[66, 5] = "否";
			array[67, 0] = "68";
			array[67, 1] = "LOW 39";
			array[67, 2] = "255";
			array[67, 3] = "202";
			array[67, 4] = "476.000M";
			array[67, 5] = "否";
			array[68, 0] = "69";
			array[68, 1] = "LOW 40";
			array[68, 2] = "255";
			array[68, 3] = "202";
			array[68, 4] = "478.000M";
			array[68, 5] = "否";
			array[69, 0] = "70";
			array[69, 1] = "LOW 41";
			array[69, 2] = "255";
			array[69, 3] = "202";
			array[69, 4] = "480.000M";
			array[69, 5] = "否";
			array[70, 0] = "71";
			array[70, 1] = "LOW 42";
			array[70, 2] = "255";
			array[70, 3] = "202";
			array[70, 4] = "482.000M";
			array[70, 5] = "否";
			array[71, 0] = "72";
			array[71, 1] = "LOW 43";
			array[71, 2] = "255";
			array[71, 3] = "202";
			array[71, 4] = "484.000M";
			array[71, 5] = "否";
			array[72, 0] = "73";
			array[72, 1] = "LOW 44";
			array[72, 2] = "255";
			array[72, 3] = "202";
			array[72, 4] = "486.000M";
			array[72, 5] = "否";
			array[73, 0] = "74";
			array[73, 1] = "LOW 45";
			array[73, 2] = "255";
			array[73, 3] = "202";
			array[73, 4] = "488.000M";
			array[73, 5] = "否";
			array[74, 0] = "75";
			array[74, 1] = "LOW 46";
			array[74, 2] = "255";
			array[74, 3] = "202";
			array[74, 4] = "490.000M";
			array[74, 5] = "否";
			array[75, 0] = "76";
			array[75, 1] = "LOW 47";
			array[75, 2] = "255";
			array[75, 3] = "202";
			array[75, 4] = "492.000M";
			array[75, 5] = "否";
			array[76, 0] = "77";
			array[76, 1] = "LOW 48";
			array[76, 2] = "255";
			array[76, 3] = "202";
			array[76, 4] = "494.000M";
			array[76, 5] = "否";
			array[77, 0] = "78";
			array[77, 1] = "LOW 49";
			array[77, 2] = "255";
			array[77, 3] = "202";
			array[77, 4] = "496.000M";
			array[77, 5] = "否";
			array[78, 0] = "79";
			array[78, 1] = "LOW 50";
			array[78, 2] = "255";
			array[78, 3] = "202";
			array[78, 4] = "498.000M";
			array[78, 5] = "否";
			array[79, 0] = "80";
			array[79, 1] = "LOW 51";
			array[79, 2] = "255";
			array[79, 3] = "202";
			array[79, 4] = "500.000M";
			array[79, 5] = "否";
			array[80, 0] = "81";
			array[80, 1] = "LOW 52";
			array[80, 2] = "255";
			array[80, 3] = "202";
			array[80, 4] = "502.000M";
			array[80, 5] = "否";
			array[81, 0] = "82";
			array[81, 1] = "LOW 53";
			array[81, 2] = "255";
			array[81, 3] = "202";
			array[81, 4] = "504.000M";
			array[81, 5] = "否";
			array[82, 0] = "83";
			array[82, 1] = "LOW 54";
			array[82, 2] = "255";
			array[82, 3] = "202";
			array[82, 4] = "506.000M";
			array[82, 5] = "否";
			array[83, 0] = "84";
			array[83, 1] = "LOW 55";
			array[83, 2] = "255";
			array[83, 3] = "202";
			array[83, 4] = "508.000M";
			array[83, 5] = "否";
			array[84, 0] = "85";
			array[84, 1] = "LOW 56";
			array[84, 2] = "255";
			array[84, 3] = "202";
			array[84, 4] = "510.000M";
			array[84, 5] = "否";
			array[85, 0] = "86";
			array[85, 1] = "LOW 57";
			array[85, 2] = "255";
			array[85, 3] = "202";
			array[85, 4] = "512.000M";
			array[85, 5] = "否";
			array[86, 0] = "87";
			array[86, 1] = "LOW 58";
			array[86, 2] = "255";
			array[86, 3] = "202";
			array[86, 4] = "514.000M";
			array[86, 5] = "否";
			array[87, 0] = "88";
			array[87, 1] = "LOW 59";
			array[87, 2] = "255";
			array[87, 3] = "202";
			array[87, 4] = "516.000M";
			array[87, 5] = "否";
			array[88, 0] = "89";
			array[88, 1] = "LOW 60";
			array[88, 2] = "255";
			array[88, 3] = "202";
			array[88, 4] = "518.000M";
			array[88, 5] = "否";
			array[89, 0] = "90";
			array[89, 1] = "LOW 61";
			array[89, 2] = "255";
			array[89, 3] = "202";
			array[89, 4] = "520.000M";
			array[89, 5] = "否";
			array[90, 0] = "91";
			array[90, 1] = "MID 1";
			array[90, 2] = "255";
			array[90, 3] = "202";
			array[90, 4] = "400.000M";
			array[90, 5] = "否";
			array[91, 0] = "92";
			array[91, 1] = "MID 2";
			array[91, 2] = "255";
			array[91, 3] = "202";
			array[91, 4] = "402.000M";
			array[91, 5] = "否";
			array[92, 0] = "93";
			array[92, 1] = "MID 3";
			array[92, 2] = "255";
			array[92, 3] = "202";
			array[92, 4] = "404.000M";
			array[92, 5] = "否";
			array[93, 0] = "94";
			array[93, 1] = "MID 4";
			array[93, 2] = "255";
			array[93, 3] = "202";
			array[93, 4] = "406.000M";
			array[93, 5] = "否";
			array[94, 0] = "95";
			array[94, 1] = "MID 5";
			array[94, 2] = "255";
			array[94, 3] = "202";
			array[94, 4] = "408.000M";
			array[94, 5] = "否";
			array[95, 0] = "96";
			array[95, 1] = "MID 6";
			array[95, 2] = "255";
			array[95, 3] = "202";
			array[95, 4] = "410.000M";
			array[95, 5] = "否";
			array[96, 0] = "97";
			array[96, 1] = "MID 7";
			array[96, 2] = "255";
			array[96, 3] = "202";
			array[96, 4] = "412.000M";
			array[96, 5] = "否";
			array[97, 0] = "98";
			array[97, 1] = "MID 8";
			array[97, 2] = "255";
			array[97, 3] = "202";
			array[97, 4] = "414.000M";
			array[97, 5] = "否";
			array[98, 0] = "99";
			array[98, 1] = "MID 9";
			array[98, 2] = "255";
			array[98, 3] = "202";
			array[98, 4] = "416.000M";
			array[98, 5] = "否";
			array[99, 0] = "100";
			array[99, 1] = "MID 10";
			array[99, 2] = "255";
			array[99, 3] = "202";
			array[99, 4] = "418.000M";
			array[99, 5] = "否";
			array[100, 0] = "101";
			array[100, 1] = "MID 11";
			array[100, 2] = "255";
			array[100, 3] = "202";
			array[100, 4] = "420.000M";
			array[100, 5] = "否";
			array[101, 0] = "102";
			array[101, 1] = "MID 12";
			array[101, 2] = "255";
			array[101, 3] = "202";
			array[101, 4] = "422.000M";
			array[101, 5] = "否";
			array[102, 0] = "103";
			array[102, 1] = "MID 13";
			array[102, 2] = "255";
			array[102, 3] = "202";
			array[102, 4] = "424.000M";
			array[102, 5] = "否";
			array[103, 0] = "104";
			array[103, 1] = "MID 14";
			array[103, 2] = "255";
			array[103, 3] = "202";
			array[103, 4] = "426.000M";
			array[103, 5] = "否";
			array[104, 0] = "105";
			array[104, 1] = "MID 15";
			array[104, 2] = "255";
			array[104, 3] = "202";
			array[104, 4] = "428.000M";
			array[104, 5] = "否";
			array[105, 0] = "106";
			array[105, 1] = "MID 16";
			array[105, 2] = "255";
			array[105, 3] = "202";
			array[105, 4] = "430.000M";
			array[105, 5] = "否";
			array[106, 0] = "107";
			array[106, 1] = "MID 17";
			array[106, 2] = "255";
			array[106, 3] = "202";
			array[106, 4] = "432.000M";
			array[106, 5] = "否";
			array[107, 0] = "108";
			array[107, 1] = "MID 18";
			array[107, 2] = "255";
			array[107, 3] = "202";
			array[107, 4] = "434.000M";
			array[107, 5] = "否";
			array[108, 0] = "109";
			array[108, 1] = "MID 19";
			array[108, 2] = "255";
			array[108, 3] = "202";
			array[108, 4] = "436.000M";
			array[108, 5] = "否";
			array[109, 0] = "110";
			array[109, 1] = "MID 20";
			array[109, 2] = "255";
			array[109, 3] = "202";
			array[109, 4] = "438.000M";
			array[109, 5] = "否";
			array[110, 0] = "111";
			array[110, 1] = "MID 21";
			array[110, 2] = "255";
			array[110, 3] = "202";
			array[110, 4] = "440.000M";
			array[110, 5] = "否";
			array[111, 0] = "112";
			array[111, 1] = "MID 22";
			array[111, 2] = "255";
			array[111, 3] = "202";
			array[111, 4] = "442.000M";
			array[111, 5] = "否";
			array[112, 0] = "113";
			array[112, 1] = "MID 23";
			array[112, 2] = "255";
			array[112, 3] = "202";
			array[112, 4] = "444.000M";
			array[112, 5] = "否";
			array[113, 0] = "114";
			array[113, 1] = "MID 24";
			array[113, 2] = "255";
			array[113, 3] = "202";
			array[113, 4] = "446.000M";
			array[113, 5] = "否";
			array[114, 0] = "115";
			array[114, 1] = "MID 25";
			array[114, 2] = "255";
			array[114, 3] = "202";
			array[114, 4] = "448.000M";
			array[114, 5] = "否";
			array[115, 0] = "116";
			array[115, 1] = "MID 26";
			array[115, 2] = "255";
			array[115, 3] = "202";
			array[115, 4] = "450.000M";
			array[115, 5] = "否";
			array[116, 0] = "117";
			array[116, 1] = "MID 27";
			array[116, 2] = "255";
			array[116, 3] = "202";
			array[116, 4] = "452.000M";
			array[116, 5] = "否";
			array[117, 0] = "118";
			array[117, 1] = "MID 28";
			array[117, 2] = "255";
			array[117, 3] = "202";
			array[117, 4] = "454.000M";
			array[117, 5] = "否";
			array[118, 0] = "119";
			array[118, 1] = "MID 29";
			array[118, 2] = "255";
			array[118, 3] = "202";
			array[118, 4] = "456.000M";
			array[118, 5] = "否";
			array[119, 0] = "120";
			array[119, 1] = "MID 30";
			array[119, 2] = "255";
			array[119, 3] = "202";
			array[119, 4] = "458.000M";
			array[119, 5] = "否";
			array[120, 0] = "121";
			array[120, 1] = "MID 31";
			array[120, 2] = "255";
			array[120, 3] = "202";
			array[120, 4] = "460.000M";
			array[120, 5] = "否";
			array[121, 0] = "122";
			array[121, 1] = "MID 32";
			array[121, 2] = "255";
			array[121, 3] = "202";
			array[121, 4] = "462.000M";
			array[121, 5] = "否";
			array[122, 0] = "123";
			array[122, 1] = "MID 33";
			array[122, 2] = "255";
			array[122, 3] = "202";
			array[122, 4] = "464.000M";
			array[122, 5] = "否";
			array[123, 0] = "124";
			array[123, 1] = "MID 34";
			array[123, 2] = "255";
			array[123, 3] = "202";
			array[123, 4] = "466.000M";
			array[123, 5] = "否";
			array[124, 0] = "125";
			array[124, 1] = "MID 35";
			array[124, 2] = "255";
			array[124, 3] = "202";
			array[124, 4] = "468.000M";
			array[124, 5] = "否";
			array[125, 0] = "126";
			array[125, 1] = "MID 36";
			array[125, 2] = "255";
			array[125, 3] = "202";
			array[125, 4] = "470.000M";
			array[125, 5] = "否";
			array[126, 0] = "127";
			array[126, 1] = "MID 37";
			array[126, 2] = "255";
			array[126, 3] = "202";
			array[126, 4] = "472.000M";
			array[126, 5] = "否";
			array[127, 0] = "128";
			array[127, 1] = "MID 38";
			array[127, 2] = "255";
			array[127, 3] = "202";
			array[127, 4] = "474.000M";
			array[127, 5] = "否";
			array[128, 0] = "129";
			array[128, 1] = "MID 39";
			array[128, 2] = "255";
			array[128, 3] = "202";
			array[128, 4] = "476.000M";
			array[128, 5] = "否";
			array[129, 0] = "130";
			array[129, 1] = "MID 40";
			array[129, 2] = "255";
			array[129, 3] = "202";
			array[129, 4] = "478.000M";
			array[129, 5] = "否";
			array[130, 0] = "131";
			array[130, 1] = "MID 41";
			array[130, 2] = "255";
			array[130, 3] = "202";
			array[130, 4] = "480.000M";
			array[130, 5] = "否";
			array[131, 0] = "132";
			array[131, 1] = "MID 42";
			array[131, 2] = "255";
			array[131, 3] = "202";
			array[131, 4] = "482.000M";
			array[131, 5] = "否";
			array[132, 0] = "133";
			array[132, 1] = "MID 43";
			array[132, 2] = "255";
			array[132, 3] = "202";
			array[132, 4] = "484.000M";
			array[132, 5] = "否";
			array[133, 0] = "134";
			array[133, 1] = "MID 44";
			array[133, 2] = "255";
			array[133, 3] = "202";
			array[133, 4] = "486.000M";
			array[133, 5] = "否";
			array[134, 0] = "135";
			array[134, 1] = "MID 45";
			array[134, 2] = "255";
			array[134, 3] = "202";
			array[134, 4] = "488.000M";
			array[134, 5] = "否";
			array[135, 0] = "136";
			array[135, 1] = "MID 46";
			array[135, 2] = "255";
			array[135, 3] = "202";
			array[135, 4] = "490.000M";
			array[135, 5] = "否";
			array[136, 0] = "137";
			array[136, 1] = "MID 47";
			array[136, 2] = "255";
			array[136, 3] = "202";
			array[136, 4] = "492.000M";
			array[136, 5] = "否";
			array[137, 0] = "138";
			array[137, 1] = "MID 48";
			array[137, 2] = "255";
			array[137, 3] = "202";
			array[137, 4] = "494.000M";
			array[137, 5] = "否";
			array[138, 0] = "139";
			array[138, 1] = "MID 49";
			array[138, 2] = "255";
			array[138, 3] = "202";
			array[138, 4] = "496.000M";
			array[138, 5] = "否";
			array[139, 0] = "140";
			array[139, 1] = "MID 50";
			array[139, 2] = "255";
			array[139, 3] = "202";
			array[139, 4] = "498.000M";
			array[139, 5] = "否";
			array[140, 0] = "141";
			array[140, 1] = "MID 51";
			array[140, 2] = "255";
			array[140, 3] = "202";
			array[140, 4] = "500.000M";
			array[140, 5] = "否";
			array[141, 0] = "142";
			array[141, 1] = "MID 52";
			array[141, 2] = "255";
			array[141, 3] = "202";
			array[141, 4] = "502.000M";
			array[141, 5] = "否";
			array[142, 0] = "143";
			array[142, 1] = "MID 53";
			array[142, 2] = "255";
			array[142, 3] = "202";
			array[142, 4] = "504.000M";
			array[142, 5] = "否";
			array[143, 0] = "144";
			array[143, 1] = "MID 54";
			array[143, 2] = "255";
			array[143, 3] = "202";
			array[143, 4] = "506.000M";
			array[143, 5] = "否";
			array[144, 0] = "145";
			array[144, 1] = "MID 55";
			array[144, 2] = "255";
			array[144, 3] = "202";
			array[144, 4] = "508.000M";
			array[144, 5] = "否";
			array[145, 0] = "146";
			array[145, 1] = "MID 56";
			array[145, 2] = "255";
			array[145, 3] = "202";
			array[145, 4] = "510.000M";
			array[145, 5] = "否";
			array[146, 0] = "147";
			array[146, 1] = "MID 57";
			array[146, 2] = "255";
			array[146, 3] = "202";
			array[146, 4] = "512.000M";
			array[146, 5] = "否";
			array[147, 0] = "148";
			array[147, 1] = "MID 58";
			array[147, 2] = "255";
			array[147, 3] = "202";
			array[147, 4] = "514.000M";
			array[147, 5] = "否";
			array[148, 0] = "149";
			array[148, 1] = "MID 59";
			array[148, 2] = "255";
			array[148, 3] = "202";
			array[148, 4] = "516.000M";
			array[148, 5] = "否";
			array[149, 0] = "150";
			array[149, 1] = "MID 60";
			array[149, 2] = "255";
			array[149, 3] = "202";
			array[149, 4] = "518.000M";
			array[149, 5] = "否";
			array[150, 0] = "151";
			array[150, 1] = "MID 61";
			array[150, 2] = "255";
			array[150, 3] = "202";
			array[150, 4] = "520.000M";
			array[150, 5] = "否";
			array[151, 0] = "152";
			array[151, 1] = "HIG 1";
			array[151, 2] = "255";
			array[151, 3] = "202";
			array[151, 4] = "400.000M";
			array[151, 5] = "否";
			array[152, 0] = "153";
			array[152, 1] = "HIG 2";
			array[152, 2] = "255";
			array[152, 3] = "202";
			array[152, 4] = "402.000M";
			array[152, 5] = "否";
			array[153, 0] = "154";
			array[153, 1] = "HIG 3";
			array[153, 2] = "255";
			array[153, 3] = "202";
			array[153, 4] = "404.000M";
			array[153, 5] = "否";
			array[154, 0] = "155";
			array[154, 1] = "HIG 4";
			array[154, 2] = "255";
			array[154, 3] = "202";
			array[154, 4] = "406.000M";
			array[154, 5] = "否";
			array[155, 0] = "156";
			array[155, 1] = "HIG 5";
			array[155, 2] = "255";
			array[155, 3] = "202";
			array[155, 4] = "408.000M";
			array[155, 5] = "否";
			array[156, 0] = "157";
			array[156, 1] = "HIG 6";
			array[156, 2] = "255";
			array[156, 3] = "202";
			array[156, 4] = "410.000M";
			array[156, 5] = "否";
			array[157, 0] = "158";
			array[157, 1] = "HIG 7";
			array[157, 2] = "255";
			array[157, 3] = "202";
			array[157, 4] = "412.000M";
			array[157, 5] = "否";
			array[158, 0] = "159";
			array[158, 1] = "HIG 8";
			array[158, 2] = "255";
			array[158, 3] = "202";
			array[158, 4] = "414.000M";
			array[158, 5] = "否";
			array[159, 0] = "160";
			array[159, 1] = "HIG 9";
			array[159, 2] = "255";
			array[159, 3] = "202";
			array[159, 4] = "416.000M";
			array[159, 5] = "否";
			array[160, 0] = "161";
			array[160, 1] = "HIG 10";
			array[160, 2] = "255";
			array[160, 3] = "202";
			array[160, 4] = "418.000M";
			array[160, 5] = "否";
			array[161, 0] = "162";
			array[161, 1] = "HIG 11";
			array[161, 2] = "255";
			array[161, 3] = "202";
			array[161, 4] = "420.000M";
			array[161, 5] = "否";
			array[162, 0] = "163";
			array[162, 1] = "HIG 12";
			array[162, 2] = "255";
			array[162, 3] = "202";
			array[162, 4] = "422.000M";
			array[162, 5] = "否";
			array[163, 0] = "164";
			array[163, 1] = "HIG 13";
			array[163, 2] = "255";
			array[163, 3] = "202";
			array[163, 4] = "424.000M";
			array[163, 5] = "否";
			array[164, 0] = "165";
			array[164, 1] = "HIG 14";
			array[164, 2] = "255";
			array[164, 3] = "202";
			array[164, 4] = "426.000M";
			array[164, 5] = "否";
			array[165, 0] = "166";
			array[165, 1] = "HIG 15";
			array[165, 2] = "255";
			array[165, 3] = "202";
			array[165, 4] = "428.000M";
			array[165, 5] = "否";
			array[166, 0] = "167";
			array[166, 1] = "HIG 16";
			array[166, 2] = "255";
			array[166, 3] = "202";
			array[166, 4] = "430.000M";
			array[166, 5] = "否";
			array[167, 0] = "168";
			array[167, 1] = "HIG 17";
			array[167, 2] = "255";
			array[167, 3] = "202";
			array[167, 4] = "432.000M";
			array[167, 5] = "否";
			array[168, 0] = "169";
			array[168, 1] = "HIG 18";
			array[168, 2] = "255";
			array[168, 3] = "202";
			array[168, 4] = "434.000M";
			array[168, 5] = "否";
			array[169, 0] = "170";
			array[169, 1] = "HIG 19";
			array[169, 2] = "255";
			array[169, 3] = "202";
			array[169, 4] = "436.000M";
			array[169, 5] = "否";
			array[170, 0] = "171";
			array[170, 1] = "HIG 20";
			array[170, 2] = "255";
			array[170, 3] = "202";
			array[170, 4] = "438.000M";
			array[170, 5] = "否";
			array[171, 0] = "172";
			array[171, 1] = "HIG 21";
			array[171, 2] = "255";
			array[171, 3] = "202";
			array[171, 4] = "440.000M";
			array[171, 5] = "否";
			array[172, 0] = "173";
			array[172, 1] = "HIG 22";
			array[172, 2] = "255";
			array[172, 3] = "202";
			array[172, 4] = "442.000M";
			array[172, 5] = "否";
			array[173, 0] = "174";
			array[173, 1] = "HIG 23";
			array[173, 2] = "255";
			array[173, 3] = "202";
			array[173, 4] = "444.000M";
			array[173, 5] = "否";
			array[174, 0] = "175";
			array[174, 1] = "HIG 24";
			array[174, 2] = "255";
			array[174, 3] = "202";
			array[174, 4] = "446.000M";
			array[174, 5] = "否";
			array[175, 0] = "176";
			array[175, 1] = "HIG 25";
			array[175, 2] = "255";
			array[175, 3] = "202";
			array[175, 4] = "448.000M";
			array[175, 5] = "否";
			array[176, 0] = "177";
			array[176, 1] = "HIG 26";
			array[176, 2] = "255";
			array[176, 3] = "202";
			array[176, 4] = "450.000M";
			array[176, 5] = "否";
			array[177, 0] = "178";
			array[177, 1] = "HIG 27";
			array[177, 2] = "255";
			array[177, 3] = "202";
			array[177, 4] = "452.000M";
			array[177, 5] = "否";
			array[178, 0] = "179";
			array[178, 1] = "HIG 28";
			array[178, 2] = "255";
			array[178, 3] = "202";
			array[178, 4] = "454.000M";
			array[178, 5] = "否";
			array[179, 0] = "180";
			array[179, 1] = "HIG 29";
			array[179, 2] = "255";
			array[179, 3] = "202";
			array[179, 4] = "456.000M";
			array[179, 5] = "否";
			array[180, 0] = "181";
			array[180, 1] = "HIG 30";
			array[180, 2] = "255";
			array[180, 3] = "202";
			array[180, 4] = "458.000M";
			array[180, 5] = "否";
			array[181, 0] = "182";
			array[181, 1] = "HIG 31";
			array[181, 2] = "255";
			array[181, 3] = "202";
			array[181, 4] = "460.000M";
			array[181, 5] = "否";
			array[182, 0] = "183";
			array[182, 1] = "HIG 32";
			array[182, 2] = "255";
			array[182, 3] = "202";
			array[182, 4] = "462.000M";
			array[182, 5] = "否";
			array[183, 0] = "184";
			array[183, 1] = "HIG 33";
			array[183, 2] = "255";
			array[183, 3] = "202";
			array[183, 4] = "464.000M";
			array[183, 5] = "否";
			array[184, 0] = "185";
			array[184, 1] = "HIG 34";
			array[184, 2] = "255";
			array[184, 3] = "202";
			array[184, 4] = "466.000M";
			array[184, 5] = "否";
			array[185, 0] = "186";
			array[185, 1] = "HIG 35";
			array[185, 2] = "255";
			array[185, 3] = "202";
			array[185, 4] = "468.000M";
			array[185, 5] = "否";
			array[186, 0] = "187";
			array[186, 1] = "HIG 36";
			array[186, 2] = "255";
			array[186, 3] = "202";
			array[186, 4] = "470.000M";
			array[186, 5] = "否";
			array[187, 0] = "188";
			array[187, 1] = "HIG 37";
			array[187, 2] = "255";
			array[187, 3] = "202";
			array[187, 4] = "472.000M";
			array[187, 5] = "否";
			array[188, 0] = "189";
			array[188, 1] = "HIG 38";
			array[188, 2] = "255";
			array[188, 3] = "202";
			array[188, 4] = "474.000M";
			array[188, 5] = "否";
			array[189, 0] = "190";
			array[189, 1] = "HIG 39";
			array[189, 2] = "255";
			array[189, 3] = "202";
			array[189, 4] = "476.000M";
			array[189, 5] = "否";
			array[190, 0] = "191";
			array[190, 1] = "HIG 40";
			array[190, 2] = "255";
			array[190, 3] = "202";
			array[190, 4] = "478.000M";
			array[190, 5] = "否";
			array[191, 0] = "192";
			array[191, 1] = "HIG 41";
			array[191, 2] = "255";
			array[191, 3] = "202";
			array[191, 4] = "480.000M";
			array[191, 5] = "否";
			array[192, 0] = "193";
			array[192, 1] = "HIG 42";
			array[192, 2] = "255";
			array[192, 3] = "202";
			array[192, 4] = "482.000M";
			array[192, 5] = "否";
			array[193, 0] = "194";
			array[193, 1] = "HIG 43";
			array[193, 2] = "255";
			array[193, 3] = "202";
			array[193, 4] = "484.000M";
			array[193, 5] = "否";
			array[194, 0] = "195";
			array[194, 1] = "HIG 44";
			array[194, 2] = "255";
			array[194, 3] = "202";
			array[194, 4] = "486.000M";
			array[194, 5] = "否";
			array[195, 0] = "196";
			array[195, 1] = "HIG 45";
			array[195, 2] = "255";
			array[195, 3] = "202";
			array[195, 4] = "488.000M";
			array[195, 5] = "否";
			array[196, 0] = "197";
			array[196, 1] = "HIG 46";
			array[196, 2] = "255";
			array[196, 3] = "202";
			array[196, 4] = "490.000M";
			array[196, 5] = "否";
			array[197, 0] = "198";
			array[197, 1] = "HIG 47";
			array[197, 2] = "255";
			array[197, 3] = "202";
			array[197, 4] = "492.000M";
			array[197, 5] = "否";
			array[198, 0] = "199";
			array[198, 1] = "HIG 48";
			array[198, 2] = "255";
			array[198, 3] = "202";
			array[198, 4] = "494.000M";
			array[198, 5] = "否";
			array[199, 0] = "200";
			array[199, 1] = "HIG 49";
			array[199, 2] = "255";
			array[199, 3] = "202";
			array[199, 4] = "496.000M";
			array[199, 5] = "否";
			array[200, 0] = "201";
			array[200, 1] = "HIG 50";
			array[200, 2] = "255";
			array[200, 3] = "202";
			array[200, 4] = "498.000M";
			array[200, 5] = "否";
			array[201, 0] = "202";
			array[201, 1] = "HIG 51";
			array[201, 2] = "255";
			array[201, 3] = "202";
			array[201, 4] = "500.000M";
			array[201, 5] = "否";
			array[202, 0] = "203";
			array[202, 1] = "HIG 52";
			array[202, 2] = "255";
			array[202, 3] = "202";
			array[202, 4] = "502.000M";
			array[202, 5] = "否";
			array[203, 0] = "204";
			array[203, 1] = "HIG 53";
			array[203, 2] = "255";
			array[203, 3] = "202";
			array[203, 4] = "504.000M";
			array[203, 5] = "否";
			array[204, 0] = "205";
			array[204, 1] = "HIG 54";
			array[204, 2] = "255";
			array[204, 3] = "202";
			array[204, 4] = "506.000M";
			array[204, 5] = "否";
			array[205, 0] = "206";
			array[205, 1] = "HIG 55";
			array[205, 2] = "255";
			array[205, 3] = "202";
			array[205, 4] = "508.000M";
			array[205, 5] = "否";
			array[206, 0] = "207";
			array[206, 1] = "HIG 56";
			array[206, 2] = "255";
			array[206, 3] = "202";
			array[206, 4] = "510.000M";
			array[206, 5] = "否";
			array[207, 0] = "208";
			array[207, 1] = "HIG 57";
			array[207, 2] = "255";
			array[207, 3] = "202";
			array[207, 4] = "512.000M";
			array[207, 5] = "否";
			array[208, 0] = "209";
			array[208, 1] = "HIG 58";
			array[208, 2] = "255";
			array[208, 3] = "202";
			array[208, 4] = "514.000M";
			array[208, 5] = "否";
			array[209, 0] = "210";
			array[209, 1] = "HIG 59";
			array[209, 2] = "255";
			array[209, 3] = "202";
			array[209, 4] = "516.000M";
			array[209, 5] = "否";
			array[210, 0] = "211";
			array[210, 1] = "HIG 60";
			array[210, 2] = "255";
			array[210, 3] = "202";
			array[210, 4] = "518.000M";
			array[210, 5] = "否";
			array[211, 0] = "212";
			array[211, 1] = "HIG 61";
			array[211, 2] = "255";
			array[211, 3] = "202";
			array[211, 4] = "520.000M";
			array[211, 5] = "否";
			array[212, 0] = "213";
			array[212, 1] = "DEV 1";
			array[212, 2] = "255";
			array[212, 3] = "202";
			array[212, 4] = "400.000M";
			array[212, 5] = "否";
			array[213, 0] = "214";
			array[213, 1] = "DEV 2";
			array[213, 2] = "255";
			array[213, 3] = "202";
			array[213, 4] = "420.000M";
			array[213, 5] = "否";
			array[214, 0] = "215";
			array[214, 1] = "DEV 3";
			array[214, 2] = "255";
			array[214, 3] = "202";
			array[214, 4] = "440.000M";
			array[214, 5] = "否";
			array[215, 0] = "216";
			array[215, 1] = "DEV 4";
			array[215, 2] = "255";
			array[215, 3] = "202";
			array[215, 4] = "460.000M";
			array[215, 5] = "否";
			array[216, 0] = "217";
			array[216, 1] = "DEV 5";
			array[216, 2] = "255";
			array[216, 3] = "202";
			array[216, 4] = "480.000M";
			array[216, 5] = "否";
			array[217, 0] = "218";
			array[217, 1] = "DEV 6";
			array[217, 2] = "255";
			array[217, 3] = "202";
			array[217, 4] = "500.000M";
			array[217, 5] = "否";
			array[218, 0] = "219";
			array[218, 1] = "DEV 7";
			array[218, 2] = "255";
			array[218, 3] = "202";
			array[218, 4] = "520.000M";
			array[218, 5] = "否";
			array[219, 0] = "220";
			array[219, 1] = "DCS 023N_1";
			array[219, 2] = "255";
			array[219, 3] = "202";
			array[219, 4] = "400.000M";
			array[219, 5] = "否";
			array[220, 0] = "221";
			array[220, 1] = "DCS 023N_2";
			array[220, 2] = "255";
			array[220, 3] = "202";
			array[220, 4] = "420.000M";
			array[220, 5] = "否";
			array[221, 0] = "222";
			array[221, 1] = "DCS 023N_3";
			array[221, 2] = "255";
			array[221, 3] = "202";
			array[221, 4] = "440.000M";
			array[221, 5] = "否";
			array[222, 0] = "223";
			array[222, 1] = "DCS 023N_4";
			array[222, 2] = "255";
			array[222, 3] = "202";
			array[222, 4] = "460.000M";
			array[222, 5] = "否";
			array[223, 0] = "224";
			array[223, 1] = "DCS 023N_5";
			array[223, 2] = "255";
			array[223, 3] = "202";
			array[223, 4] = "480.000M";
			array[223, 5] = "否";
			array[224, 0] = "225";
			array[224, 1] = "DCS 023N_6";
			array[224, 2] = "255";
			array[224, 3] = "202";
			array[224, 4] = "500.000M";
			array[224, 5] = "否";
			array[225, 0] = "226";
			array[225, 1] = "DCS 023N_7";
			array[225, 2] = "255";
			array[225, 3] = "202";
			array[225, 4] = "520.000M";
			array[225, 5] = "否";
			array[226, 0] = "227";
			array[226, 1] = "CTC1 62.5HZ";
			array[226, 2] = "255";
			array[226, 3] = "202";
			array[226, 4] = "400.000M";
			array[226, 5] = "否";
			array[227, 0] = "228";
			array[227, 1] = "CTC1 62.5HZ";
			array[227, 2] = "255";
			array[227, 3] = "202";
			array[227, 4] = "420.000M";
			array[227, 5] = "否";
			array[228, 0] = "229";
			array[228, 1] = "CTC1 62.5HZ";
			array[228, 2] = "255";
			array[228, 3] = "202";
			array[228, 4] = "440.000M";
			array[228, 5] = "否";
			array[229, 0] = "230";
			array[229, 1] = "CTC1 62.5HZ";
			array[229, 2] = "255";
			array[229, 3] = "202";
			array[229, 4] = "460.000M";
			array[229, 5] = "否";
			array[230, 0] = "231";
			array[230, 1] = "CTC1 62.5HZ";
			array[230, 2] = "255";
			array[230, 3] = "202";
			array[230, 4] = "480.000M";
			array[230, 5] = "否";
			array[231, 0] = "232";
			array[231, 1] = "CTC1 62.5HZ";
			array[231, 2] = "255";
			array[231, 3] = "202";
			array[231, 4] = "500.000M";
			array[231, 5] = "否";
			array[232, 0] = "233";
			array[232, 1] = "CTC1 62.5HZ";
			array[232, 2] = "255";
			array[232, 3] = "202";
			array[232, 4] = "520.000M";
			array[232, 5] = "否";
			array[233, 0] = "234";
			array[233, 1] = "CTC1 91.5HZ";
			array[233, 2] = "255";
			array[233, 3] = "202";
			array[233, 4] = "400.000M";
			array[233, 5] = "否";
			array[234, 0] = "235";
			array[234, 1] = "CTC1 91.5HZ";
			array[234, 2] = "255";
			array[234, 3] = "202";
			array[234, 4] = "420.000M";
			array[234, 5] = "否";
			array[235, 0] = "236";
			array[235, 1] = "CTC1 91.5HZ";
			array[235, 2] = "255";
			array[235, 3] = "202";
			array[235, 4] = "440.000M";
			array[235, 5] = "否";
			array[236, 0] = "237";
			array[236, 1] = "CTC1 91.5HZ";
			array[236, 2] = "255";
			array[236, 3] = "202";
			array[236, 4] = "460.000M";
			array[236, 5] = "否";
			array[237, 0] = "238";
			array[237, 1] = "CTC1 91.5HZ";
			array[237, 2] = "255";
			array[237, 3] = "202";
			array[237, 4] = "480.000M";
			array[237, 5] = "否";
			array[238, 0] = "239";
			array[238, 1] = "CTC1 91.5HZ";
			array[238, 2] = "255";
			array[238, 3] = "202";
			array[238, 4] = "500.000M";
			array[238, 5] = "否";
			array[239, 0] = "240";
			array[239, 1] = "CTC1 91.5HZ";
			array[239, 2] = "255";
			array[239, 3] = "202";
			array[239, 4] = "520.000M";
			array[239, 5] = "否";
			array[240, 0] = "241";
			array[240, 1] = "CTC1 151.4HZ";
			array[240, 2] = "255";
			array[240, 3] = "202";
			array[240, 4] = "400.000M";
			array[240, 5] = "否";
			array[241, 0] = "242";
			array[241, 1] = "CTC1 151.4HZ";
			array[241, 2] = "255";
			array[241, 3] = "202";
			array[241, 4] = "420.000M";
			array[241, 5] = "否";
			array[242, 0] = "243";
			array[242, 1] = "CTC1 151.4HZ";
			array[242, 2] = "255";
			array[242, 3] = "202";
			array[242, 4] = "440.000M";
			array[242, 5] = "否";
			array[243, 0] = "244";
			array[243, 1] = "CTC1 151.4HZ";
			array[243, 2] = "255";
			array[243, 3] = "202";
			array[243, 4] = "460.000M";
			array[243, 5] = "否";
			array[244, 0] = "245";
			array[244, 1] = "CTC1 151.4HZ";
			array[244, 2] = "255";
			array[244, 3] = "202";
			array[244, 4] = "480.000M";
			array[244, 5] = "否";
			array[245, 0] = "246";
			array[245, 1] = "CTC1 151.4HZ";
			array[245, 2] = "255";
			array[245, 3] = "202";
			array[245, 4] = "500.000M";
			array[245, 5] = "否";
			array[246, 0] = "247";
			array[246, 1] = "CTC1 151.4HZ";
			array[246, 2] = "255";
			array[246, 3] = "202";
			array[246, 4] = "520.000M";
			array[246, 5] = "否";
			array[247, 0] = "248";
			array[247, 1] = "CTC1 192.8HZ";
			array[247, 2] = "255";
			array[247, 3] = "202";
			array[247, 4] = "400.000M";
			array[247, 5] = "否";
			array[248, 0] = "249";
			array[248, 1] = "CTC1 192.8HZ";
			array[248, 2] = "255";
			array[248, 3] = "202";
			array[248, 4] = "420.000M";
			array[248, 5] = "否";
			array[249, 0] = "250";
			array[249, 1] = "CTC1 192.8HZ";
			array[249, 2] = "255";
			array[249, 3] = "202";
			array[249, 4] = "440.000M";
			array[249, 5] = "否";
			array[250, 0] = "251";
			array[250, 1] = "CTC1 192.8HZ";
			array[250, 2] = "255";
			array[250, 3] = "202";
			array[250, 4] = "460.000M";
			array[250, 5] = "否";
			array[251, 0] = "252";
			array[251, 1] = "CTC1 192.8HZ";
			array[251, 2] = "255";
			array[251, 3] = "202";
			array[251, 4] = "480.000M";
			array[251, 5] = "否";
			array[252, 0] = "253";
			array[252, 1] = "CTC1 192.8HZ";
			array[252, 2] = "255";
			array[252, 3] = "202";
			array[252, 4] = "500.000M";
			array[252, 5] = "否";
			array[253, 0] = "254";
			array[253, 1] = "CTC1 192.8HZ";
			array[253, 2] = "255";
			array[253, 3] = "202";
			array[253, 4] = "520.000M";
			array[253, 5] = "否";
			array[254, 0] = "255";
			array[254, 1] = "CTC1 254.1HZ";
			array[254, 2] = "255";
			array[254, 3] = "202";
			array[254, 4] = "400.000M";
			array[254, 5] = "否";
			array[255, 0] = "256";
			array[255, 1] = "CTC1 254.1HZ";
			array[255, 2] = "255";
			array[255, 3] = "202";
			array[255, 4] = "420.000M";
			array[255, 5] = "否";
			array[256, 0] = "257";
			array[256, 1] = "CTC1 254.1HZ";
			array[256, 2] = "255";
			array[256, 3] = "202";
			array[256, 4] = "440.000M";
			array[256, 5] = "否";
			array[257, 0] = "258";
			array[257, 1] = "CTC1 254.1HZ";
			array[257, 2] = "255";
			array[257, 3] = "202";
			array[257, 4] = "460.000M";
			array[257, 5] = "否";
			array[258, 0] = "259";
			array[258, 1] = "CTC1 254.1HZ";
			array[258, 2] = "255";
			array[258, 3] = "202";
			array[258, 4] = "480.000M";
			array[258, 5] = "否";
			array[259, 0] = "260";
			array[259, 1] = "CTC1 254.1HZ";
			array[259, 2] = "255";
			array[259, 3] = "202";
			array[259, 4] = "500.000M";
			array[259, 5] = "否";
			array[260, 0] = "261";
			array[260, 1] = "CTC1 254.1HZ";
			array[260, 2] = "255";
			array[260, 3] = "202";
			array[260, 4] = "520.000M";
			array[260, 5] = "否";
			array[261, 0] = "262";
			array[261, 1] = "DTMF DEV 1";
			array[261, 2] = "255";
			array[261, 3] = "202";
			array[261, 4] = "400.000M";
			array[261, 5] = "否";
			array[262, 0] = "263";
			array[262, 1] = "DTMF DEV 2";
			array[262, 2] = "255";
			array[262, 3] = "202";
			array[262, 4] = "420.000M";
			array[262, 5] = "否";
			array[263, 0] = "264";
			array[263, 1] = "DTMF DEV 3";
			array[263, 2] = "255";
			array[263, 3] = "202";
			array[263, 4] = "440.000M";
			array[263, 5] = "否";
			array[264, 0] = "265";
			array[264, 1] = "DTMF DEV 4";
			array[264, 2] = "255";
			array[264, 3] = "202";
			array[264, 4] = "460.000M";
			array[264, 5] = "否";
			array[265, 0] = "266";
			array[265, 1] = "DTMF DEV 5";
			array[265, 2] = "255";
			array[265, 3] = "202";
			array[265, 4] = "480.000M";
			array[265, 5] = "否";
			array[266, 0] = "267";
			array[266, 1] = "DTMF DEV 6";
			array[266, 2] = "255";
			array[266, 3] = "202";
			array[266, 4] = "500.000M";
			array[266, 5] = "否";
			array[267, 0] = "268";
			array[267, 1] = "DTMF DEV 7";
			array[267, 2] = "255";
			array[267, 3] = "202";
			array[267, 4] = "520.000M";
			array[267, 5] = "否";
			array[268, 0] = "269";
			array[268, 1] = "1750 DEV 1";
			array[268, 2] = "255";
			array[268, 3] = "202";
			array[268, 4] = "400.000M";
			array[268, 5] = "否";
			array[269, 0] = "270";
			array[269, 1] = "1750 DEV 2";
			array[269, 2] = "255";
			array[269, 3] = "202";
			array[269, 4] = "420.000M";
			array[269, 5] = "否";
			array[270, 0] = "271";
			array[270, 1] = "1750 DEV 3";
			array[270, 2] = "255";
			array[270, 3] = "202";
			array[270, 4] = "440.000M";
			array[270, 5] = "否";
			array[271, 0] = "272";
			array[271, 1] = "1750 DEV 4";
			array[271, 2] = "255";
			array[271, 3] = "202";
			array[271, 4] = "460.000M";
			array[271, 5] = "否";
			array[272, 0] = "273";
			array[272, 1] = "1750 DEV 5";
			array[272, 2] = "255";
			array[272, 3] = "202";
			array[272, 4] = "480.000M";
			array[272, 5] = "否";
			array[273, 0] = "274";
			array[273, 1] = "1750 DEV 6";
			array[273, 2] = "255";
			array[273, 3] = "202";
			array[273, 4] = "500.000M";
			array[273, 5] = "否";
			array[274, 0] = "275";
			array[274, 1] = "1750 DEV 7";
			array[274, 2] = "255";
			array[274, 3] = "202";
			array[274, 4] = "520.000M";
			array[274, 5] = "否";
			array[275, 0] = "276";
			array[275, 1] = "NAR SQL";
			array[275, 2] = "255";
			array[275, 3] = "202";
			array[275, 4] = "420.025M";
			array[275, 5] = "否";
			this.ConStrTable33 = array;
			array = new string[276, 6];
			array[0, 0] = "1";
			array[0, 1] = "接收灵敏度1";
			array[0, 2] = "255";
			array[0, 3] = "202";
			array[0, 4] = "400.025M";
			array[0, 5] = "否";
			array[1, 0] = "2";
			array[1, 1] = "接收灵敏度2";
			array[1, 2] = "255";
			array[1, 3] = "202";
			array[1, 4] = "410.025M";
			array[1, 5] = "否";
			array[2, 0] = "3";
			array[2, 1] = "接收灵敏度3";
			array[2, 2] = "255";
			array[2, 3] = "202";
			array[2, 4] = "420.025M";
			array[2, 5] = "否";
			array[3, 0] = "4";
			array[3, 1] = "接收灵敏度4";
			array[3, 2] = "255";
			array[3, 3] = "202";
			array[3, 4] = "430.025M";
			array[3, 5] = "否";
			array[4, 0] = "5";
			array[4, 1] = "接收灵敏度5";
			array[4, 2] = "255";
			array[4, 3] = "202";
			array[4, 4] = "440.025M";
			array[4, 5] = "否";
			array[5, 0] = "6";
			array[5, 1] = "接收灵敏度6";
			array[5, 2] = "255";
			array[5, 3] = "202";
			array[5, 4] = "450.025M";
			array[5, 5] = "否";
			array[6, 0] = "7";
			array[6, 1] = "接收灵敏度7";
			array[6, 2] = "255";
			array[6, 3] = "202";
			array[6, 4] = "460.025M";
			array[6, 5] = "否";
			array[7, 0] = "8";
			array[7, 1] = "接收灵敏度8";
			array[7, 2] = "255";
			array[7, 3] = "202";
			array[7, 4] = "470.025M";
			array[7, 5] = "否";
			array[8, 0] = "9";
			array[8, 1] = "接收灵敏度9";
			array[8, 2] = "255";
			array[8, 3] = "202";
			array[8, 4] = "480.025M";
			array[8, 5] = "否";
			array[9, 0] = "10";
			array[9, 1] = "接收灵敏度A";
			array[9, 2] = "255";
			array[9, 3] = "202";
			array[9, 4] = "490.025M";
			array[9, 5] = "否";
			array[10, 0] = "11";
			array[10, 1] = "接收灵敏度B";
			array[10, 2] = "255";
			array[10, 3] = "202";
			array[10, 4] = "500.975M";
			array[10, 5] = "否";
			array[11, 0] = "12";
			array[11, 1] = "接收灵敏度C";
			array[11, 2] = "255";
			array[11, 3] = "202";
			array[11, 4] = "510.025M";
			array[11, 5] = "否";
			array[12, 0] = "13";
			array[12, 1] = "接收灵敏度D";
			array[12, 2] = "255";
			array[12, 3] = "202";
			array[12, 4] = "519.975M";
			array[12, 5] = "否";
			array[13, 0] = "14";
			array[13, 1] = "1级静噪1";
			array[13, 2] = "255";
			array[13, 3] = "202";
			array[13, 4] = "400.025M";
			array[13, 5] = "否";
			array[14, 0] = "15";
			array[14, 1] = "1级静噪2";
			array[14, 2] = "255";
			array[14, 3] = "202";
			array[14, 4] = "420.025M";
			array[14, 5] = "否";
			array[15, 0] = "16";
			array[15, 1] = "1级静噪3";
			array[15, 2] = "255";
			array[15, 3] = "202";
			array[15, 4] = "440.025M";
			array[15, 5] = "否";
			array[16, 0] = "17";
			array[16, 1] = "1级静噪4";
			array[16, 2] = "255";
			array[16, 3] = "202";
			array[16, 4] = "460.025M";
			array[16, 5] = "否";
			array[17, 0] = "18";
			array[17, 1] = "1级静噪5";
			array[17, 2] = "255";
			array[17, 3] = "202";
			array[17, 4] = "480.025M";
			array[17, 5] = "否";
			array[18, 0] = "19";
			array[18, 1] = "1级静噪6";
			array[18, 2] = "255";
			array[18, 3] = "202";
			array[18, 4] = "500.025M";
			array[18, 5] = "否";
			array[19, 0] = "20";
			array[19, 1] = "1级静噪7";
			array[19, 2] = "255";
			array[19, 3] = "202";
			array[19, 4] = "519.975M";
			array[19, 5] = "否";
			array[20, 0] = "21";
			array[20, 1] = "9级静噪1";
			array[20, 2] = "255";
			array[20, 3] = "202";
			array[20, 4] = "400.025M";
			array[20, 5] = "否";
			array[21, 0] = "22";
			array[21, 1] = "9级静噪2";
			array[21, 2] = "255";
			array[21, 3] = "202";
			array[21, 4] = "420.025M";
			array[21, 5] = "否";
			array[22, 0] = "23";
			array[22, 1] = "9级静噪3";
			array[22, 2] = "255";
			array[22, 3] = "202";
			array[22, 4] = "440.025M";
			array[22, 5] = "否";
			array[23, 0] = "24";
			array[23, 1] = "9级静噪4";
			array[23, 2] = "255";
			array[23, 3] = "202";
			array[23, 4] = "460.025M";
			array[23, 5] = "否";
			array[24, 0] = "25";
			array[24, 1] = "9级静噪5";
			array[24, 2] = "255";
			array[24, 3] = "202";
			array[24, 4] = "480.025M";
			array[24, 5] = "否";
			array[25, 0] = "26";
			array[25, 1] = "9级静噪6";
			array[25, 2] = "255";
			array[25, 3] = "202";
			array[25, 4] = "500.025M";
			array[25, 5] = "否";
			array[26, 0] = "27";
			array[26, 1] = "9级静噪7";
			array[26, 2] = "255";
			array[26, 3] = "202";
			array[26, 4] = "519.975M";
			array[26, 5] = "否";
			array[27, 0] = "28";
			array[27, 1] = "1格场强指示";
			array[27, 2] = "255";
			array[27, 3] = "202";
			array[27, 4] = "420.025M";
			array[27, 5] = "是";
			array[28, 0] = "29";
			array[28, 1] = "满格场强指示";
			array[28, 2] = "255";
			array[28, 3] = "202";
			array[28, 4] = "420.025M";
			array[28, 5] = "是";
			array[29, 0] = "30";
			array[29, 1] = "低功率1";
			array[29, 2] = "255";
			array[29, 3] = "202";
			array[29, 4] = "400.000M";
			array[29, 5] = "否";
			array[30, 0] = "31";
			array[30, 1] = "低功率2";
			array[30, 2] = "255";
			array[30, 3] = "202";
			array[30, 4] = "402.000M";
			array[30, 5] = "否";
			array[31, 0] = "32";
			array[31, 1] = "低功率3";
			array[31, 2] = "255";
			array[31, 3] = "202";
			array[31, 4] = "404.000M";
			array[31, 5] = "否";
			array[32, 0] = "33";
			array[32, 1] = "低功率4";
			array[32, 2] = "255";
			array[32, 3] = "202";
			array[32, 4] = "406.000M";
			array[32, 5] = "否";
			array[33, 0] = "34";
			array[33, 1] = "低功率5";
			array[33, 2] = "255";
			array[33, 3] = "202";
			array[33, 4] = "408.000M";
			array[33, 5] = "否";
			array[34, 0] = "35";
			array[34, 1] = "低功率6";
			array[34, 2] = "255";
			array[34, 3] = "202";
			array[34, 4] = "410.000M";
			array[34, 5] = "否";
			array[35, 0] = "36";
			array[35, 1] = "低功率7";
			array[35, 2] = "255";
			array[35, 3] = "202";
			array[35, 4] = "412.000M";
			array[35, 5] = "否";
			array[36, 0] = "37";
			array[36, 1] = "低功率8";
			array[36, 2] = "255";
			array[36, 3] = "202";
			array[36, 4] = "414.000M";
			array[36, 5] = "否";
			array[37, 0] = "38";
			array[37, 1] = "低功率9";
			array[37, 2] = "255";
			array[37, 3] = "202";
			array[37, 4] = "416.000M";
			array[37, 5] = "否";
			array[38, 0] = "39";
			array[38, 1] = "低功率10";
			array[38, 2] = "255";
			array[38, 3] = "202";
			array[38, 4] = "418.000M";
			array[38, 5] = "否";
			array[39, 0] = "40";
			array[39, 1] = "低功率11";
			array[39, 2] = "255";
			array[39, 3] = "202";
			array[39, 4] = "420.000M";
			array[39, 5] = "否";
			array[40, 0] = "41";
			array[40, 1] = "低功率12";
			array[40, 2] = "255";
			array[40, 3] = "202";
			array[40, 4] = "422.000M";
			array[40, 5] = "否";
			array[41, 0] = "42";
			array[41, 1] = "低功率13";
			array[41, 2] = "255";
			array[41, 3] = "202";
			array[41, 4] = "424.000M";
			array[41, 5] = "否";
			array[42, 0] = "43";
			array[42, 1] = "低功率14";
			array[42, 2] = "255";
			array[42, 3] = "202";
			array[42, 4] = "426.000M";
			array[42, 5] = "否";
			array[43, 0] = "44";
			array[43, 1] = "低功率15";
			array[43, 2] = "255";
			array[43, 3] = "202";
			array[43, 4] = "428.000M";
			array[43, 5] = "否";
			array[44, 0] = "45";
			array[44, 1] = "低功率16";
			array[44, 2] = "255";
			array[44, 3] = "202";
			array[44, 4] = "430.000M";
			array[44, 5] = "否";
			array[45, 0] = "46";
			array[45, 1] = "低功率17";
			array[45, 2] = "255";
			array[45, 3] = "202";
			array[45, 4] = "432.000M";
			array[45, 5] = "否";
			array[46, 0] = "47";
			array[46, 1] = "低功率18";
			array[46, 2] = "255";
			array[46, 3] = "202";
			array[46, 4] = "434.000M";
			array[46, 5] = "否";
			array[47, 0] = "48";
			array[47, 1] = "低功率19";
			array[47, 2] = "255";
			array[47, 3] = "202";
			array[47, 4] = "436.000M";
			array[47, 5] = "否";
			array[48, 0] = "49";
			array[48, 1] = "低功率20";
			array[48, 2] = "255";
			array[48, 3] = "202";
			array[48, 4] = "438.000M";
			array[48, 5] = "否";
			array[49, 0] = "50";
			array[49, 1] = "低功率21";
			array[49, 2] = "255";
			array[49, 3] = "202";
			array[49, 4] = "440.000M";
			array[49, 5] = "否";
			array[50, 0] = "51";
			array[50, 1] = "低功率22";
			array[50, 2] = "255";
			array[50, 3] = "202";
			array[50, 4] = "442.000M";
			array[50, 5] = "否";
			array[51, 0] = "52";
			array[51, 1] = "低功率23";
			array[51, 2] = "255";
			array[51, 3] = "202";
			array[51, 4] = "444.000M";
			array[51, 5] = "否";
			array[52, 0] = "53";
			array[52, 1] = "低功率24";
			array[52, 2] = "255";
			array[52, 3] = "202";
			array[52, 4] = "446.000M";
			array[52, 5] = "否";
			array[53, 0] = "54";
			array[53, 1] = "低功率25";
			array[53, 2] = "255";
			array[53, 3] = "202";
			array[53, 4] = "448.000M";
			array[53, 5] = "否";
			array[54, 0] = "55";
			array[54, 1] = "低功率26";
			array[54, 2] = "255";
			array[54, 3] = "202";
			array[54, 4] = "450.000M";
			array[54, 5] = "否";
			array[55, 0] = "56";
			array[55, 1] = "低功率27";
			array[55, 2] = "255";
			array[55, 3] = "202";
			array[55, 4] = "452.000M";
			array[55, 5] = "否";
			array[56, 0] = "57";
			array[56, 1] = "低功率28";
			array[56, 2] = "255";
			array[56, 3] = "202";
			array[56, 4] = "454.000M";
			array[56, 5] = "否";
			array[57, 0] = "58";
			array[57, 1] = "低功率29";
			array[57, 2] = "255";
			array[57, 3] = "202";
			array[57, 4] = "456.000M";
			array[57, 5] = "否";
			array[58, 0] = "59";
			array[58, 1] = "低功率30";
			array[58, 2] = "255";
			array[58, 3] = "202";
			array[58, 4] = "458.000M";
			array[58, 5] = "否";
			array[59, 0] = "60";
			array[59, 1] = "低功率31";
			array[59, 2] = "255";
			array[59, 3] = "202";
			array[59, 4] = "460.000M";
			array[59, 5] = "否";
			array[60, 0] = "61";
			array[60, 1] = "低功率32";
			array[60, 2] = "255";
			array[60, 3] = "202";
			array[60, 4] = "462.000M";
			array[60, 5] = "否";
			array[61, 0] = "62";
			array[61, 1] = "低功率33";
			array[61, 2] = "255";
			array[61, 3] = "202";
			array[61, 4] = "464.000M";
			array[61, 5] = "否";
			array[62, 0] = "63";
			array[62, 1] = "低功率34";
			array[62, 2] = "255";
			array[62, 3] = "202";
			array[62, 4] = "466.000M";
			array[62, 5] = "否";
			array[63, 0] = "64";
			array[63, 1] = "低功率35";
			array[63, 2] = "255";
			array[63, 3] = "202";
			array[63, 4] = "468.000M";
			array[63, 5] = "否";
			array[64, 0] = "65";
			array[64, 1] = "低功率36";
			array[64, 2] = "255";
			array[64, 3] = "202";
			array[64, 4] = "470.000M";
			array[64, 5] = "否";
			array[65, 0] = "66";
			array[65, 1] = "低功率37";
			array[65, 2] = "255";
			array[65, 3] = "202";
			array[65, 4] = "472.000M";
			array[65, 5] = "否";
			array[66, 0] = "67";
			array[66, 1] = "低功率38";
			array[66, 2] = "255";
			array[66, 3] = "202";
			array[66, 4] = "474.000M";
			array[66, 5] = "否";
			array[67, 0] = "68";
			array[67, 1] = "低功率39";
			array[67, 2] = "255";
			array[67, 3] = "202";
			array[67, 4] = "476.000M";
			array[67, 5] = "否";
			array[68, 0] = "69";
			array[68, 1] = "低功率40";
			array[68, 2] = "255";
			array[68, 3] = "202";
			array[68, 4] = "478.000M";
			array[68, 5] = "否";
			array[69, 0] = "70";
			array[69, 1] = "低功率41";
			array[69, 2] = "255";
			array[69, 3] = "202";
			array[69, 4] = "480.000M";
			array[69, 5] = "否";
			array[70, 0] = "71";
			array[70, 1] = "低功率42";
			array[70, 2] = "255";
			array[70, 3] = "202";
			array[70, 4] = "482.000M";
			array[70, 5] = "否";
			array[71, 0] = "72";
			array[71, 1] = "低功率43";
			array[71, 2] = "255";
			array[71, 3] = "202";
			array[71, 4] = "484.000M";
			array[71, 5] = "否";
			array[72, 0] = "73";
			array[72, 1] = "低功率44";
			array[72, 2] = "255";
			array[72, 3] = "202";
			array[72, 4] = "486.000M";
			array[72, 5] = "否";
			array[73, 0] = "74";
			array[73, 1] = "低功率45";
			array[73, 2] = "255";
			array[73, 3] = "202";
			array[73, 4] = "488.000M";
			array[73, 5] = "否";
			array[74, 0] = "75";
			array[74, 1] = "低功率46";
			array[74, 2] = "255";
			array[74, 3] = "202";
			array[74, 4] = "490.000M";
			array[74, 5] = "否";
			array[75, 0] = "76";
			array[75, 1] = "低功率47";
			array[75, 2] = "255";
			array[75, 3] = "202";
			array[75, 4] = "492.000M";
			array[75, 5] = "否";
			array[76, 0] = "77";
			array[76, 1] = "低功率48";
			array[76, 2] = "255";
			array[76, 3] = "202";
			array[76, 4] = "494.000M";
			array[76, 5] = "否";
			array[77, 0] = "78";
			array[77, 1] = "低功率49";
			array[77, 2] = "255";
			array[77, 3] = "202";
			array[77, 4] = "496.000M";
			array[77, 5] = "否";
			array[78, 0] = "79";
			array[78, 1] = "低功率50";
			array[78, 2] = "255";
			array[78, 3] = "202";
			array[78, 4] = "498.000M";
			array[78, 5] = "否";
			array[79, 0] = "80";
			array[79, 1] = "低功率51";
			array[79, 2] = "255";
			array[79, 3] = "202";
			array[79, 4] = "500.000M";
			array[79, 5] = "否";
			array[80, 0] = "81";
			array[80, 1] = "低功率52";
			array[80, 2] = "255";
			array[80, 3] = "202";
			array[80, 4] = "502.000M";
			array[80, 5] = "否";
			array[81, 0] = "82";
			array[81, 1] = "低功率53";
			array[81, 2] = "255";
			array[81, 3] = "202";
			array[81, 4] = "504.000M";
			array[81, 5] = "否";
			array[82, 0] = "83";
			array[82, 1] = "低功率54";
			array[82, 2] = "255";
			array[82, 3] = "202";
			array[82, 4] = "506.000M";
			array[82, 5] = "否";
			array[83, 0] = "84";
			array[83, 1] = "低功率55";
			array[83, 2] = "255";
			array[83, 3] = "202";
			array[83, 4] = "508.000M";
			array[83, 5] = "否";
			array[84, 0] = "85";
			array[84, 1] = "低功率56";
			array[84, 2] = "255";
			array[84, 3] = "202";
			array[84, 4] = "510.000M";
			array[84, 5] = "否";
			array[85, 0] = "86";
			array[85, 1] = "低功率57";
			array[85, 2] = "255";
			array[85, 3] = "202";
			array[85, 4] = "512.000M";
			array[85, 5] = "否";
			array[86, 0] = "87";
			array[86, 1] = "低功率58";
			array[86, 2] = "255";
			array[86, 3] = "202";
			array[86, 4] = "514.000M";
			array[86, 5] = "否";
			array[87, 0] = "88";
			array[87, 1] = "低功率59";
			array[87, 2] = "255";
			array[87, 3] = "202";
			array[87, 4] = "516.000M";
			array[87, 5] = "否";
			array[88, 0] = "89";
			array[88, 1] = "低功率60";
			array[88, 2] = "255";
			array[88, 3] = "202";
			array[88, 4] = "518.000M";
			array[88, 5] = "否";
			array[89, 0] = "90";
			array[89, 1] = "低功率61";
			array[89, 2] = "255";
			array[89, 3] = "202";
			array[89, 4] = "520.000M";
			array[89, 5] = "否";
			array[90, 0] = "91";
			array[90, 1] = "中功率1";
			array[90, 2] = "255";
			array[90, 3] = "202";
			array[90, 4] = "400.000M";
			array[90, 5] = "否";
			array[91, 0] = "92";
			array[91, 1] = "中功率2";
			array[91, 2] = "255";
			array[91, 3] = "202";
			array[91, 4] = "402.000M";
			array[91, 5] = "否";
			array[92, 0] = "93";
			array[92, 1] = "中功率3";
			array[92, 2] = "255";
			array[92, 3] = "202";
			array[92, 4] = "404.000M";
			array[92, 5] = "否";
			array[93, 0] = "94";
			array[93, 1] = "中功率4";
			array[93, 2] = "255";
			array[93, 3] = "202";
			array[93, 4] = "406.000M";
			array[93, 5] = "否";
			array[94, 0] = "95";
			array[94, 1] = "中功率5";
			array[94, 2] = "255";
			array[94, 3] = "202";
			array[94, 4] = "408.000M";
			array[94, 5] = "否";
			array[95, 0] = "96";
			array[95, 1] = "中功率6";
			array[95, 2] = "255";
			array[95, 3] = "202";
			array[95, 4] = "410.000M";
			array[95, 5] = "否";
			array[96, 0] = "97";
			array[96, 1] = "中功率7";
			array[96, 2] = "255";
			array[96, 3] = "202";
			array[96, 4] = "412.000M";
			array[96, 5] = "否";
			array[97, 0] = "98";
			array[97, 1] = "中功率8";
			array[97, 2] = "255";
			array[97, 3] = "202";
			array[97, 4] = "414.000M";
			array[97, 5] = "否";
			array[98, 0] = "99";
			array[98, 1] = "中功率9";
			array[98, 2] = "255";
			array[98, 3] = "202";
			array[98, 4] = "416.000M";
			array[98, 5] = "否";
			array[99, 0] = "100";
			array[99, 1] = "中功率10";
			array[99, 2] = "255";
			array[99, 3] = "202";
			array[99, 4] = "418.000M";
			array[99, 5] = "否";
			array[100, 0] = "101";
			array[100, 1] = "中功率11";
			array[100, 2] = "255";
			array[100, 3] = "202";
			array[100, 4] = "420.000M";
			array[100, 5] = "否";
			array[101, 0] = "102";
			array[101, 1] = "中功率12";
			array[101, 2] = "255";
			array[101, 3] = "202";
			array[101, 4] = "422.000M";
			array[101, 5] = "否";
			array[102, 0] = "103";
			array[102, 1] = "中功率13";
			array[102, 2] = "255";
			array[102, 3] = "202";
			array[102, 4] = "424.000M";
			array[102, 5] = "否";
			array[103, 0] = "104";
			array[103, 1] = "中功率14";
			array[103, 2] = "255";
			array[103, 3] = "202";
			array[103, 4] = "426.000M";
			array[103, 5] = "否";
			array[104, 0] = "105";
			array[104, 1] = "中功率15";
			array[104, 2] = "255";
			array[104, 3] = "202";
			array[104, 4] = "428.000M";
			array[104, 5] = "否";
			array[105, 0] = "106";
			array[105, 1] = "中功率16";
			array[105, 2] = "255";
			array[105, 3] = "202";
			array[105, 4] = "430.000M";
			array[105, 5] = "否";
			array[106, 0] = "107";
			array[106, 1] = "中功率17";
			array[106, 2] = "255";
			array[106, 3] = "202";
			array[106, 4] = "432.000M";
			array[106, 5] = "否";
			array[107, 0] = "108";
			array[107, 1] = "中功率18";
			array[107, 2] = "255";
			array[107, 3] = "202";
			array[107, 4] = "434.000M";
			array[107, 5] = "否";
			array[108, 0] = "109";
			array[108, 1] = "中功率19";
			array[108, 2] = "255";
			array[108, 3] = "202";
			array[108, 4] = "436.000M";
			array[108, 5] = "否";
			array[109, 0] = "110";
			array[109, 1] = "中功率20";
			array[109, 2] = "255";
			array[109, 3] = "202";
			array[109, 4] = "438.000M";
			array[109, 5] = "否";
			array[110, 0] = "111";
			array[110, 1] = "中功率21";
			array[110, 2] = "255";
			array[110, 3] = "202";
			array[110, 4] = "440.000M";
			array[110, 5] = "否";
			array[111, 0] = "112";
			array[111, 1] = "中功率22";
			array[111, 2] = "255";
			array[111, 3] = "202";
			array[111, 4] = "442.000M";
			array[111, 5] = "否";
			array[112, 0] = "113";
			array[112, 1] = "中功率23";
			array[112, 2] = "255";
			array[112, 3] = "202";
			array[112, 4] = "444.000M";
			array[112, 5] = "否";
			array[113, 0] = "114";
			array[113, 1] = "中功率24";
			array[113, 2] = "255";
			array[113, 3] = "202";
			array[113, 4] = "446.000M";
			array[113, 5] = "否";
			array[114, 0] = "115";
			array[114, 1] = "中功率25";
			array[114, 2] = "255";
			array[114, 3] = "202";
			array[114, 4] = "448.000M";
			array[114, 5] = "否";
			array[115, 0] = "116";
			array[115, 1] = "中功率26";
			array[115, 2] = "255";
			array[115, 3] = "202";
			array[115, 4] = "450.000M";
			array[115, 5] = "否";
			array[116, 0] = "117";
			array[116, 1] = "中功率27";
			array[116, 2] = "255";
			array[116, 3] = "202";
			array[116, 4] = "452.000M";
			array[116, 5] = "否";
			array[117, 0] = "118";
			array[117, 1] = "中功率28";
			array[117, 2] = "255";
			array[117, 3] = "202";
			array[117, 4] = "454.000M";
			array[117, 5] = "否";
			array[118, 0] = "119";
			array[118, 1] = "中功率29";
			array[118, 2] = "255";
			array[118, 3] = "202";
			array[118, 4] = "456.000M";
			array[118, 5] = "否";
			array[119, 0] = "120";
			array[119, 1] = "中功率30";
			array[119, 2] = "255";
			array[119, 3] = "202";
			array[119, 4] = "458.000M";
			array[119, 5] = "否";
			array[120, 0] = "121";
			array[120, 1] = "中功率31";
			array[120, 2] = "255";
			array[120, 3] = "202";
			array[120, 4] = "460.000M";
			array[120, 5] = "否";
			array[121, 0] = "122";
			array[121, 1] = "中功率32";
			array[121, 2] = "255";
			array[121, 3] = "202";
			array[121, 4] = "462.000M";
			array[121, 5] = "否";
			array[122, 0] = "123";
			array[122, 1] = "中功率33";
			array[122, 2] = "255";
			array[122, 3] = "202";
			array[122, 4] = "464.000M";
			array[122, 5] = "否";
			array[123, 0] = "124";
			array[123, 1] = "中功率34";
			array[123, 2] = "255";
			array[123, 3] = "202";
			array[123, 4] = "466.000M";
			array[123, 5] = "否";
			array[124, 0] = "125";
			array[124, 1] = "中功率35";
			array[124, 2] = "255";
			array[124, 3] = "202";
			array[124, 4] = "468.000M";
			array[124, 5] = "否";
			array[125, 0] = "126";
			array[125, 1] = "中功率36";
			array[125, 2] = "255";
			array[125, 3] = "202";
			array[125, 4] = "470.000M";
			array[125, 5] = "否";
			array[126, 0] = "127";
			array[126, 1] = "中功率37";
			array[126, 2] = "255";
			array[126, 3] = "202";
			array[126, 4] = "472.000M";
			array[126, 5] = "否";
			array[127, 0] = "128";
			array[127, 1] = "中功率38";
			array[127, 2] = "255";
			array[127, 3] = "202";
			array[127, 4] = "474.000M";
			array[127, 5] = "否";
			array[128, 0] = "129";
			array[128, 1] = "中功率39";
			array[128, 2] = "255";
			array[128, 3] = "202";
			array[128, 4] = "476.000M";
			array[128, 5] = "否";
			array[129, 0] = "130";
			array[129, 1] = "中功率40";
			array[129, 2] = "255";
			array[129, 3] = "202";
			array[129, 4] = "478.000M";
			array[129, 5] = "否";
			array[130, 0] = "131";
			array[130, 1] = "中功率41";
			array[130, 2] = "255";
			array[130, 3] = "202";
			array[130, 4] = "480.000M";
			array[130, 5] = "否";
			array[131, 0] = "132";
			array[131, 1] = "中功率42";
			array[131, 2] = "255";
			array[131, 3] = "202";
			array[131, 4] = "482.000M";
			array[131, 5] = "否";
			array[132, 0] = "133";
			array[132, 1] = "中功率43";
			array[132, 2] = "255";
			array[132, 3] = "202";
			array[132, 4] = "484.000M";
			array[132, 5] = "否";
			array[133, 0] = "134";
			array[133, 1] = "中功率44";
			array[133, 2] = "255";
			array[133, 3] = "202";
			array[133, 4] = "486.000M";
			array[133, 5] = "否";
			array[134, 0] = "135";
			array[134, 1] = "中功率45";
			array[134, 2] = "255";
			array[134, 3] = "202";
			array[134, 4] = "488.000M";
			array[134, 5] = "否";
			array[135, 0] = "136";
			array[135, 1] = "中功率46";
			array[135, 2] = "255";
			array[135, 3] = "202";
			array[135, 4] = "490.000M";
			array[135, 5] = "否";
			array[136, 0] = "137";
			array[136, 1] = "中功率47";
			array[136, 2] = "255";
			array[136, 3] = "202";
			array[136, 4] = "492.000M";
			array[136, 5] = "否";
			array[137, 0] = "138";
			array[137, 1] = "中功率48";
			array[137, 2] = "255";
			array[137, 3] = "202";
			array[137, 4] = "494.000M";
			array[137, 5] = "否";
			array[138, 0] = "139";
			array[138, 1] = "中功率49";
			array[138, 2] = "255";
			array[138, 3] = "202";
			array[138, 4] = "496.000M";
			array[138, 5] = "否";
			array[139, 0] = "140";
			array[139, 1] = "中功率50";
			array[139, 2] = "255";
			array[139, 3] = "202";
			array[139, 4] = "498.000M";
			array[139, 5] = "否";
			array[140, 0] = "141";
			array[140, 1] = "中功率51";
			array[140, 2] = "255";
			array[140, 3] = "202";
			array[140, 4] = "500.000M";
			array[140, 5] = "否";
			array[141, 0] = "142";
			array[141, 1] = "中功率52";
			array[141, 2] = "255";
			array[141, 3] = "202";
			array[141, 4] = "502.000M";
			array[141, 5] = "否";
			array[142, 0] = "143";
			array[142, 1] = "中功率53";
			array[142, 2] = "255";
			array[142, 3] = "202";
			array[142, 4] = "504.000M";
			array[142, 5] = "否";
			array[143, 0] = "144";
			array[143, 1] = "中功率54";
			array[143, 2] = "255";
			array[143, 3] = "202";
			array[143, 4] = "506.000M";
			array[143, 5] = "否";
			array[144, 0] = "145";
			array[144, 1] = "中功率55";
			array[144, 2] = "255";
			array[144, 3] = "202";
			array[144, 4] = "508.000M";
			array[144, 5] = "否";
			array[145, 0] = "146";
			array[145, 1] = "中功率56";
			array[145, 2] = "255";
			array[145, 3] = "202";
			array[145, 4] = "510.000M";
			array[145, 5] = "否";
			array[146, 0] = "147";
			array[146, 1] = "中功率57";
			array[146, 2] = "255";
			array[146, 3] = "202";
			array[146, 4] = "512.000M";
			array[146, 5] = "否";
			array[147, 0] = "148";
			array[147, 1] = "中功率58";
			array[147, 2] = "255";
			array[147, 3] = "202";
			array[147, 4] = "514.000M";
			array[147, 5] = "否";
			array[148, 0] = "149";
			array[148, 1] = "中功率59";
			array[148, 2] = "255";
			array[148, 3] = "202";
			array[148, 4] = "516.000M";
			array[148, 5] = "否";
			array[149, 0] = "150";
			array[149, 1] = "中功率60";
			array[149, 2] = "255";
			array[149, 3] = "202";
			array[149, 4] = "518.000M";
			array[149, 5] = "否";
			array[150, 0] = "151";
			array[150, 1] = "中功率61";
			array[150, 2] = "255";
			array[150, 3] = "202";
			array[150, 4] = "520.000M";
			array[150, 5] = "否";
			array[151, 0] = "152";
			array[151, 1] = "高功率1";
			array[151, 2] = "255";
			array[151, 3] = "202";
			array[151, 4] = "400.000M";
			array[151, 5] = "否";
			array[152, 0] = "153";
			array[152, 1] = "高功率2";
			array[152, 2] = "255";
			array[152, 3] = "202";
			array[152, 4] = "402.000M";
			array[152, 5] = "否";
			array[153, 0] = "154";
			array[153, 1] = "高功率3";
			array[153, 2] = "255";
			array[153, 3] = "202";
			array[153, 4] = "404.000M";
			array[153, 5] = "否";
			array[154, 0] = "155";
			array[154, 1] = "高功率4";
			array[154, 2] = "255";
			array[154, 3] = "202";
			array[154, 4] = "406.000M";
			array[154, 5] = "否";
			array[155, 0] = "156";
			array[155, 1] = "高功率5";
			array[155, 2] = "255";
			array[155, 3] = "202";
			array[155, 4] = "408.000M";
			array[155, 5] = "否";
			array[156, 0] = "157";
			array[156, 1] = "高功率6";
			array[156, 2] = "255";
			array[156, 3] = "202";
			array[156, 4] = "410.000M";
			array[156, 5] = "否";
			array[157, 0] = "158";
			array[157, 1] = "高功率7";
			array[157, 2] = "255";
			array[157, 3] = "202";
			array[157, 4] = "412.000M";
			array[157, 5] = "否";
			array[158, 0] = "159";
			array[158, 1] = "高功率8";
			array[158, 2] = "255";
			array[158, 3] = "202";
			array[158, 4] = "414.000M";
			array[158, 5] = "否";
			array[159, 0] = "160";
			array[159, 1] = "高功率9";
			array[159, 2] = "255";
			array[159, 3] = "202";
			array[159, 4] = "416.000M";
			array[159, 5] = "否";
			array[160, 0] = "161";
			array[160, 1] = "高功率10";
			array[160, 2] = "255";
			array[160, 3] = "202";
			array[160, 4] = "418.000M";
			array[160, 5] = "否";
			array[161, 0] = "162";
			array[161, 1] = "高功率11";
			array[161, 2] = "255";
			array[161, 3] = "202";
			array[161, 4] = "420.000M";
			array[161, 5] = "否";
			array[162, 0] = "163";
			array[162, 1] = "高功率12";
			array[162, 2] = "255";
			array[162, 3] = "202";
			array[162, 4] = "422.000M";
			array[162, 5] = "否";
			array[163, 0] = "164";
			array[163, 1] = "高功率13";
			array[163, 2] = "255";
			array[163, 3] = "202";
			array[163, 4] = "424.000M";
			array[163, 5] = "否";
			array[164, 0] = "165";
			array[164, 1] = "高功率14";
			array[164, 2] = "255";
			array[164, 3] = "202";
			array[164, 4] = "426.000M";
			array[164, 5] = "否";
			array[165, 0] = "166";
			array[165, 1] = "高功率15";
			array[165, 2] = "255";
			array[165, 3] = "202";
			array[165, 4] = "428.000M";
			array[165, 5] = "否";
			array[166, 0] = "167";
			array[166, 1] = "高功率16";
			array[166, 2] = "255";
			array[166, 3] = "202";
			array[166, 4] = "430.000M";
			array[166, 5] = "否";
			array[167, 0] = "168";
			array[167, 1] = "高功率17";
			array[167, 2] = "255";
			array[167, 3] = "202";
			array[167, 4] = "432.000M";
			array[167, 5] = "否";
			array[168, 0] = "169";
			array[168, 1] = "高功率18";
			array[168, 2] = "255";
			array[168, 3] = "202";
			array[168, 4] = "434.000M";
			array[168, 5] = "否";
			array[169, 0] = "170";
			array[169, 1] = "高功率19";
			array[169, 2] = "255";
			array[169, 3] = "202";
			array[169, 4] = "436.000M";
			array[169, 5] = "否";
			array[170, 0] = "171";
			array[170, 1] = "高功率20";
			array[170, 2] = "255";
			array[170, 3] = "202";
			array[170, 4] = "438.000M";
			array[170, 5] = "否";
			array[171, 0] = "172";
			array[171, 1] = "高功率21";
			array[171, 2] = "255";
			array[171, 3] = "202";
			array[171, 4] = "440.000M";
			array[171, 5] = "否";
			array[172, 0] = "173";
			array[172, 1] = "高功率22";
			array[172, 2] = "255";
			array[172, 3] = "202";
			array[172, 4] = "442.000M";
			array[172, 5] = "否";
			array[173, 0] = "174";
			array[173, 1] = "高功率23";
			array[173, 2] = "255";
			array[173, 3] = "202";
			array[173, 4] = "444.000M";
			array[173, 5] = "否";
			array[174, 0] = "175";
			array[174, 1] = "高功率24";
			array[174, 2] = "255";
			array[174, 3] = "202";
			array[174, 4] = "446.000M";
			array[174, 5] = "否";
			array[175, 0] = "176";
			array[175, 1] = "高功率25";
			array[175, 2] = "255";
			array[175, 3] = "202";
			array[175, 4] = "448.000M";
			array[175, 5] = "否";
			array[176, 0] = "177";
			array[176, 1] = "高功率26";
			array[176, 2] = "255";
			array[176, 3] = "202";
			array[176, 4] = "450.000M";
			array[176, 5] = "否";
			array[177, 0] = "178";
			array[177, 1] = "高功率27";
			array[177, 2] = "255";
			array[177, 3] = "202";
			array[177, 4] = "452.000M";
			array[177, 5] = "否";
			array[178, 0] = "179";
			array[178, 1] = "高功率28";
			array[178, 2] = "255";
			array[178, 3] = "202";
			array[178, 4] = "454.000M";
			array[178, 5] = "否";
			array[179, 0] = "180";
			array[179, 1] = "高功率29";
			array[179, 2] = "255";
			array[179, 3] = "202";
			array[179, 4] = "456.000M";
			array[179, 5] = "否";
			array[180, 0] = "181";
			array[180, 1] = "高功率30";
			array[180, 2] = "255";
			array[180, 3] = "202";
			array[180, 4] = "458.000M";
			array[180, 5] = "否";
			array[181, 0] = "182";
			array[181, 1] = "高功率31";
			array[181, 2] = "255";
			array[181, 3] = "202";
			array[181, 4] = "460.000M";
			array[181, 5] = "否";
			array[182, 0] = "183";
			array[182, 1] = "高功率32";
			array[182, 2] = "255";
			array[182, 3] = "202";
			array[182, 4] = "462.000M";
			array[182, 5] = "否";
			array[183, 0] = "184";
			array[183, 1] = "高功率33";
			array[183, 2] = "255";
			array[183, 3] = "202";
			array[183, 4] = "464.000M";
			array[183, 5] = "否";
			array[184, 0] = "185";
			array[184, 1] = "高功率34";
			array[184, 2] = "255";
			array[184, 3] = "202";
			array[184, 4] = "466.000M";
			array[184, 5] = "否";
			array[185, 0] = "186";
			array[185, 1] = "高功率35";
			array[185, 2] = "255";
			array[185, 3] = "202";
			array[185, 4] = "468.000M";
			array[185, 5] = "否";
			array[186, 0] = "187";
			array[186, 1] = "高功率36";
			array[186, 2] = "255";
			array[186, 3] = "202";
			array[186, 4] = "470.000M";
			array[186, 5] = "否";
			array[187, 0] = "188";
			array[187, 1] = "高功率37";
			array[187, 2] = "255";
			array[187, 3] = "202";
			array[187, 4] = "472.000M";
			array[187, 5] = "否";
			array[188, 0] = "189";
			array[188, 1] = "高功率38";
			array[188, 2] = "255";
			array[188, 3] = "202";
			array[188, 4] = "474.000M";
			array[188, 5] = "否";
			array[189, 0] = "190";
			array[189, 1] = "高功率39";
			array[189, 2] = "255";
			array[189, 3] = "202";
			array[189, 4] = "476.000M";
			array[189, 5] = "否";
			array[190, 0] = "191";
			array[190, 1] = "高功率40";
			array[190, 2] = "255";
			array[190, 3] = "202";
			array[190, 4] = "478.000M";
			array[190, 5] = "否";
			array[191, 0] = "192";
			array[191, 1] = "高功率41";
			array[191, 2] = "255";
			array[191, 3] = "202";
			array[191, 4] = "480.000M";
			array[191, 5] = "否";
			array[192, 0] = "193";
			array[192, 1] = "高功率42";
			array[192, 2] = "255";
			array[192, 3] = "202";
			array[192, 4] = "482.000M";
			array[192, 5] = "否";
			array[193, 0] = "194";
			array[193, 1] = "高功率43";
			array[193, 2] = "255";
			array[193, 3] = "202";
			array[193, 4] = "484.000M";
			array[193, 5] = "否";
			array[194, 0] = "195";
			array[194, 1] = "高功率44";
			array[194, 2] = "255";
			array[194, 3] = "202";
			array[194, 4] = "486.000M";
			array[194, 5] = "否";
			array[195, 0] = "196";
			array[195, 1] = "高功率45";
			array[195, 2] = "255";
			array[195, 3] = "202";
			array[195, 4] = "488.000M";
			array[195, 5] = "否";
			array[196, 0] = "197";
			array[196, 1] = "高功率46";
			array[196, 2] = "255";
			array[196, 3] = "202";
			array[196, 4] = "490.000M";
			array[196, 5] = "否";
			array[197, 0] = "198";
			array[197, 1] = "高功率47";
			array[197, 2] = "255";
			array[197, 3] = "202";
			array[197, 4] = "492.000M";
			array[197, 5] = "否";
			array[198, 0] = "199";
			array[198, 1] = "高功率48";
			array[198, 2] = "255";
			array[198, 3] = "202";
			array[198, 4] = "494.000M";
			array[198, 5] = "否";
			array[199, 0] = "200";
			array[199, 1] = "高功率49";
			array[199, 2] = "255";
			array[199, 3] = "202";
			array[199, 4] = "496.000M";
			array[199, 5] = "否";
			array[200, 0] = "201";
			array[200, 1] = "高功率50";
			array[200, 2] = "255";
			array[200, 3] = "202";
			array[200, 4] = "498.000M";
			array[200, 5] = "否";
			array[201, 0] = "202";
			array[201, 1] = "高功率51";
			array[201, 2] = "255";
			array[201, 3] = "202";
			array[201, 4] = "500.000M";
			array[201, 5] = "否";
			array[202, 0] = "203";
			array[202, 1] = "高功率52";
			array[202, 2] = "255";
			array[202, 3] = "202";
			array[202, 4] = "502.000M";
			array[202, 5] = "否";
			array[203, 0] = "204";
			array[203, 1] = "高功率53";
			array[203, 2] = "255";
			array[203, 3] = "202";
			array[203, 4] = "504.000M";
			array[203, 5] = "否";
			array[204, 0] = "205";
			array[204, 1] = "高功率54";
			array[204, 2] = "255";
			array[204, 3] = "202";
			array[204, 4] = "506.000M";
			array[204, 5] = "否";
			array[205, 0] = "206";
			array[205, 1] = "高功率55";
			array[205, 2] = "255";
			array[205, 3] = "202";
			array[205, 4] = "508.000M";
			array[205, 5] = "否";
			array[206, 0] = "207";
			array[206, 1] = "高功率56";
			array[206, 2] = "255";
			array[206, 3] = "202";
			array[206, 4] = "510.000M";
			array[206, 5] = "否";
			array[207, 0] = "208";
			array[207, 1] = "高功率57";
			array[207, 2] = "255";
			array[207, 3] = "202";
			array[207, 4] = "512.000M";
			array[207, 5] = "否";
			array[208, 0] = "209";
			array[208, 1] = "高功率58";
			array[208, 2] = "255";
			array[208, 3] = "202";
			array[208, 4] = "514.000M";
			array[208, 5] = "否";
			array[209, 0] = "210";
			array[209, 1] = "高功率59";
			array[209, 2] = "255";
			array[209, 3] = "202";
			array[209, 4] = "516.000M";
			array[209, 5] = "否";
			array[210, 0] = "211";
			array[210, 1] = "高功率60";
			array[210, 2] = "255";
			array[210, 3] = "202";
			array[210, 4] = "518.000M";
			array[210, 5] = "否";
			array[211, 0] = "212";
			array[211, 1] = "高功率61";
			array[211, 2] = "255";
			array[211, 3] = "202";
			array[211, 4] = "520.000M";
			array[211, 5] = "否";
			array[212, 0] = "213";
			array[212, 1] = "发射频偏1";
			array[212, 2] = "255";
			array[212, 3] = "202";
			array[212, 4] = "400.000M";
			array[212, 5] = "否";
			array[213, 0] = "214";
			array[213, 1] = "发射频偏2";
			array[213, 2] = "255";
			array[213, 3] = "202";
			array[213, 4] = "420.000M";
			array[213, 5] = "否";
			array[214, 0] = "215";
			array[214, 1] = "发射频偏3";
			array[214, 2] = "255";
			array[214, 3] = "202";
			array[214, 4] = "440.000M";
			array[214, 5] = "否";
			array[215, 0] = "216";
			array[215, 1] = "发射频偏4";
			array[215, 2] = "255";
			array[215, 3] = "202";
			array[215, 4] = "460.000M";
			array[215, 5] = "否";
			array[216, 0] = "217";
			array[216, 1] = "发射频偏5";
			array[216, 2] = "255";
			array[216, 3] = "202";
			array[216, 4] = "480.000M";
			array[216, 5] = "否";
			array[217, 0] = "218";
			array[217, 1] = "发射频偏6";
			array[217, 2] = "255";
			array[217, 3] = "202";
			array[217, 4] = "500.000M";
			array[217, 5] = "否";
			array[218, 0] = "219";
			array[218, 1] = "发射频偏7";
			array[218, 2] = "255";
			array[218, 3] = "202";
			array[218, 4] = "520.000M";
			array[218, 5] = "否";
			array[219, 0] = "220";
			array[219, 1] = "数字023N_1";
			array[219, 2] = "255";
			array[219, 3] = "202";
			array[219, 4] = "400.000M";
			array[219, 5] = "否";
			array[220, 0] = "221";
			array[220, 1] = "数字023N_2";
			array[220, 2] = "255";
			array[220, 3] = "202";
			array[220, 4] = "420.000M";
			array[220, 5] = "否";
			array[221, 0] = "222";
			array[221, 1] = "数字023N_3";
			array[221, 2] = "255";
			array[221, 3] = "202";
			array[221, 4] = "440.000M";
			array[221, 5] = "否";
			array[222, 0] = "223";
			array[222, 1] = "数字023N_4";
			array[222, 2] = "255";
			array[222, 3] = "202";
			array[222, 4] = "460.000M";
			array[222, 5] = "否";
			array[223, 0] = "224";
			array[223, 1] = "数字023N_5";
			array[223, 2] = "255";
			array[223, 3] = "202";
			array[223, 4] = "480.000M";
			array[223, 5] = "否";
			array[224, 0] = "225";
			array[224, 1] = "数字023N_6";
			array[224, 2] = "255";
			array[224, 3] = "202";
			array[224, 4] = "500.000M";
			array[224, 5] = "否";
			array[225, 0] = "226";
			array[225, 1] = "数字023N_7";
			array[225, 2] = "255";
			array[225, 3] = "202";
			array[225, 4] = "520.000M";
			array[225, 5] = "否";
			array[226, 0] = "227";
			array[226, 1] = "CTC1 62.5HZ";
			array[226, 2] = "255";
			array[226, 3] = "202";
			array[226, 4] = "400.000M";
			array[226, 5] = "否";
			array[227, 0] = "228";
			array[227, 1] = "CTC1 62.5HZ";
			array[227, 2] = "255";
			array[227, 3] = "202";
			array[227, 4] = "420.000M";
			array[227, 5] = "否";
			array[228, 0] = "229";
			array[228, 1] = "CTC1 62.5HZ";
			array[228, 2] = "255";
			array[228, 3] = "202";
			array[228, 4] = "440.000M";
			array[228, 5] = "否";
			array[229, 0] = "230";
			array[229, 1] = "CTC1 62.5HZ";
			array[229, 2] = "255";
			array[229, 3] = "202";
			array[229, 4] = "460.000M";
			array[229, 5] = "否";
			array[230, 0] = "231";
			array[230, 1] = "CTC1 62.5HZ";
			array[230, 2] = "255";
			array[230, 3] = "202";
			array[230, 4] = "480.000M";
			array[230, 5] = "否";
			array[231, 0] = "232";
			array[231, 1] = "CTC1 62.5HZ";
			array[231, 2] = "255";
			array[231, 3] = "202";
			array[231, 4] = "500.000M";
			array[231, 5] = "否";
			array[232, 0] = "233";
			array[232, 1] = "CTC1 62.5HZ";
			array[232, 2] = "255";
			array[232, 3] = "202";
			array[232, 4] = "520.000M";
			array[232, 5] = "否";
			array[233, 0] = "234";
			array[233, 1] = "CTC1 91.5HZ";
			array[233, 2] = "255";
			array[233, 3] = "202";
			array[233, 4] = "400.000M";
			array[233, 5] = "否";
			array[234, 0] = "235";
			array[234, 1] = "CTC1 91.5HZ";
			array[234, 2] = "255";
			array[234, 3] = "202";
			array[234, 4] = "420.000M";
			array[234, 5] = "否";
			array[235, 0] = "236";
			array[235, 1] = "CTC1 91.5HZ";
			array[235, 2] = "255";
			array[235, 3] = "202";
			array[235, 4] = "440.000M";
			array[235, 5] = "否";
			array[236, 0] = "237";
			array[236, 1] = "CTC1 91.5HZ";
			array[236, 2] = "255";
			array[236, 3] = "202";
			array[236, 4] = "460.000M";
			array[236, 5] = "否";
			array[237, 0] = "238";
			array[237, 1] = "CTC1 91.5HZ";
			array[237, 2] = "255";
			array[237, 3] = "202";
			array[237, 4] = "480.000M";
			array[237, 5] = "否";
			array[238, 0] = "239";
			array[238, 1] = "CTC1 91.5HZ";
			array[238, 2] = "255";
			array[238, 3] = "202";
			array[238, 4] = "500.000M";
			array[238, 5] = "否";
			array[239, 0] = "240";
			array[239, 1] = "CTC1 91.5HZ";
			array[239, 2] = "255";
			array[239, 3] = "202";
			array[239, 4] = "520.000M";
			array[239, 5] = "否";
			array[240, 0] = "241";
			array[240, 1] = "CTC1 151.4HZ";
			array[240, 2] = "255";
			array[240, 3] = "202";
			array[240, 4] = "400.000M";
			array[240, 5] = "否";
			array[241, 0] = "242";
			array[241, 1] = "CTC1 151.4HZ";
			array[241, 2] = "255";
			array[241, 3] = "202";
			array[241, 4] = "420.000M";
			array[241, 5] = "否";
			array[242, 0] = "243";
			array[242, 1] = "CTC1 151.4HZ";
			array[242, 2] = "255";
			array[242, 3] = "202";
			array[242, 4] = "440.000M";
			array[242, 5] = "否";
			array[243, 0] = "244";
			array[243, 1] = "CTC1 151.4HZ";
			array[243, 2] = "255";
			array[243, 3] = "202";
			array[243, 4] = "460.000M";
			array[243, 5] = "否";
			array[244, 0] = "245";
			array[244, 1] = "CTC1 151.4HZ";
			array[244, 2] = "255";
			array[244, 3] = "202";
			array[244, 4] = "480.000M";
			array[244, 5] = "否";
			array[245, 0] = "246";
			array[245, 1] = "CTC1 151.4HZ";
			array[245, 2] = "255";
			array[245, 3] = "202";
			array[245, 4] = "500.000M";
			array[245, 5] = "否";
			array[246, 0] = "247";
			array[246, 1] = "CTC1 151.4HZ";
			array[246, 2] = "255";
			array[246, 3] = "202";
			array[246, 4] = "520.000M";
			array[246, 5] = "否";
			array[247, 0] = "248";
			array[247, 1] = "CTC1 192.8HZ";
			array[247, 2] = "255";
			array[247, 3] = "202";
			array[247, 4] = "400.000M";
			array[247, 5] = "否";
			array[248, 0] = "249";
			array[248, 1] = "CTC1 192.8HZ";
			array[248, 2] = "255";
			array[248, 3] = "202";
			array[248, 4] = "420.000M";
			array[248, 5] = "否";
			array[249, 0] = "250";
			array[249, 1] = "CTC1 192.8HZ";
			array[249, 2] = "255";
			array[249, 3] = "202";
			array[249, 4] = "440.000M";
			array[249, 5] = "否";
			array[250, 0] = "251";
			array[250, 1] = "CTC1 192.8HZ";
			array[250, 2] = "255";
			array[250, 3] = "202";
			array[250, 4] = "460.000M";
			array[250, 5] = "否";
			array[251, 0] = "252";
			array[251, 1] = "CTC1 192.8HZ";
			array[251, 2] = "255";
			array[251, 3] = "202";
			array[251, 4] = "480.000M";
			array[251, 5] = "否";
			array[252, 0] = "253";
			array[252, 1] = "CTC1 192.8HZ";
			array[252, 2] = "255";
			array[252, 3] = "202";
			array[252, 4] = "500.000M";
			array[252, 5] = "否";
			array[253, 0] = "254";
			array[253, 1] = "CTC1 192.8HZ";
			array[253, 2] = "255";
			array[253, 3] = "202";
			array[253, 4] = "520.000M";
			array[253, 5] = "否";
			array[254, 0] = "255";
			array[254, 1] = "CTC1 254.1HZ";
			array[254, 2] = "255";
			array[254, 3] = "202";
			array[254, 4] = "400.000M";
			array[254, 5] = "否";
			array[255, 0] = "256";
			array[255, 1] = "CTC1 254.1HZ";
			array[255, 2] = "255";
			array[255, 3] = "202";
			array[255, 4] = "420.000M";
			array[255, 5] = "否";
			array[256, 0] = "257";
			array[256, 1] = "CTC1 254.1HZ";
			array[256, 2] = "255";
			array[256, 3] = "202";
			array[256, 4] = "440.000M";
			array[256, 5] = "否";
			array[257, 0] = "258";
			array[257, 1] = "CTC1 254.1HZ";
			array[257, 2] = "255";
			array[257, 3] = "202";
			array[257, 4] = "460.000M";
			array[257, 5] = "否";
			array[258, 0] = "259";
			array[258, 1] = "CTC1 254.1HZ";
			array[258, 2] = "255";
			array[258, 3] = "202";
			array[258, 4] = "480.000M";
			array[258, 5] = "否";
			array[259, 0] = "260";
			array[259, 1] = "CTC1 254.1HZ";
			array[259, 2] = "255";
			array[259, 3] = "202";
			array[259, 4] = "500.000M";
			array[259, 5] = "否";
			array[260, 0] = "261";
			array[260, 1] = "CTC1 254.1HZ";
			array[260, 2] = "255";
			array[260, 3] = "202";
			array[260, 4] = "520.000M";
			array[260, 5] = "否";
			array[261, 0] = "262";
			array[261, 1] = "DTMF 频偏1";
			array[261, 2] = "255";
			array[261, 3] = "202";
			array[261, 4] = "400.000M";
			array[261, 5] = "否";
			array[262, 0] = "263";
			array[262, 1] = "DTMF 频偏2";
			array[262, 2] = "255";
			array[262, 3] = "202";
			array[262, 4] = "420.000M";
			array[262, 5] = "否";
			array[263, 0] = "264";
			array[263, 1] = "DTMF 频偏3";
			array[263, 2] = "255";
			array[263, 3] = "202";
			array[263, 4] = "440.000M";
			array[263, 5] = "否";
			array[264, 0] = "265";
			array[264, 1] = "DTMF 频偏4";
			array[264, 2] = "255";
			array[264, 3] = "202";
			array[264, 4] = "460.000M";
			array[264, 5] = "否";
			array[265, 0] = "266";
			array[265, 1] = "DTMF 频偏5";
			array[265, 2] = "255";
			array[265, 3] = "202";
			array[265, 4] = "480.000M";
			array[265, 5] = "否";
			array[266, 0] = "267";
			array[266, 1] = "DTMF 频偏6";
			array[266, 2] = "255";
			array[266, 3] = "202";
			array[266, 4] = "500.000M";
			array[266, 5] = "否";
			array[267, 0] = "268";
			array[267, 1] = "DTMF 频偏7";
			array[267, 2] = "255";
			array[267, 3] = "202";
			array[267, 4] = "520.000M";
			array[267, 5] = "否";
			array[268, 0] = "269";
			array[268, 1] = "1750 频偏1";
			array[268, 2] = "255";
			array[268, 3] = "202";
			array[268, 4] = "400.000M";
			array[268, 5] = "否";
			array[269, 0] = "270";
			array[269, 1] = "1750 频偏2";
			array[269, 2] = "255";
			array[269, 3] = "202";
			array[269, 4] = "420.000M";
			array[269, 5] = "否";
			array[270, 0] = "271";
			array[270, 1] = "1750 频偏3";
			array[270, 2] = "255";
			array[270, 3] = "202";
			array[270, 4] = "440.000M";
			array[270, 5] = "否";
			array[271, 0] = "272";
			array[271, 1] = "1750 频偏4";
			array[271, 2] = "255";
			array[271, 3] = "202";
			array[271, 4] = "460.000M";
			array[271, 5] = "否";
			array[272, 0] = "273";
			array[272, 1] = "1750 频偏5";
			array[272, 2] = "255";
			array[272, 3] = "202";
			array[272, 4] = "480.000M";
			array[272, 5] = "否";
			array[273, 0] = "274";
			array[273, 1] = "1750 频偏6";
			array[273, 2] = "255";
			array[273, 3] = "202";
			array[273, 4] = "500.000M";
			array[273, 5] = "否";
			array[274, 0] = "275";
			array[274, 1] = "1750 频偏7";
			array[274, 2] = "255";
			array[274, 3] = "202";
			array[274, 4] = "520.000M";
			array[274, 5] = "否";
			array[275, 0] = "276";
			array[275, 1] = "窄带 静噪";
			array[275, 2] = "255";
			array[275, 3] = "202";
			array[275, 4] = "420.025M";
			array[275, 5] = "否";
			this.ConStrTable3 = array;
			this.ConStrTable3Num = new int[]
			{
				13,
				7,
				7,
				2,
				61,
				61,
				61,
				7,
				7,
				7,
				7,
				7,
				7,
				7,
				7,
				7,
				1
			};
			this.ConStrTable1ListNum = new int[]
			{
				9,
				12,
				15,
				17,
				80,
				83,
				86,
				101,
				104,
				107,
				108
			};
			this.ConStrTable2ListNum = new int[]
			{
				9,
				13,
				17,
				19,
				112,
				116,
				120,
				140,
				144,
				148,
				149
			};
			this.ConStrTable3ListNum = new int[]
			{
				13,
				20,
				27,
				29,
				212,
				219,
				226,
				5,
				12,
				19,
				20
			};
			this.ConStrTable01Num = new int[]
			{
				9,
				12,
				15,
				17,
				38,
				59,
				80,
				83,
				86,
				89,
				92,
				95,
				98,
				101,
				104,
				107,
				108
			};
			this.ConStrTable02Num = new int[]
			{
				9,
				13,
				17,
				19,
				50,
				81,
				112,
				116,
				120,
				124,
				128,
				132,
				136,
				140,
				144,
				148,
				149
			};
			this.ConStrTable03Num = new int[]
			{
				13,
				20,
				27,
				29,
				90,
				151,
				212,
				219,
				226,
				233,
				240,
				247,
				254,
				261,
				268,
				275,
				276
			};
			this.BaudRadio = "9600";
			this.ConOneTmReadCt = 32;
			this.ConOneTmWriteCt = 32;
			this.ConTetBegAdd = 5808;
			this.ConTestBand1Tm = 4;
			this.ConTestBand2Tm = 5;
			this.ConTestBand3Tm = 9;
			this.ConTestReadDataTm = 18;
			this.ConTestWriteDataTm = 18;
			this.GiFilePathName = "TestModDef_Old.icf";
			this.TabControlBuf = new int[3];
			this.GbWRCurreDataEn = false;
			this.OnlyOneLine = false;
			this.ComFail = false;
			this.GbTestMod = false;
			this.GbAutoAdd = false;
			this.GbAtLineMod = false;
			this.GbItemAjdEn = false;
			this.GiTestWriteDataTm = 3;
			this.CurrentCom = 1;
			this.SendByte = 0;
			this.RxBuffer = new byte[200];
			this.CommuCt = 0;
			this.CommuItem = 0;
			this.components = null;
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00038DC4 File Offset: 0x00036FC4
		private void CtrLResAllPro(object sender, EventArgs e)
		{
			if (this.GbTestMod)
			{
				this.button1.Text = TestModWin.Button_EngCh[Class1.English_En, 11];
				this.button2.Enabled = false;
				this.button9.Enabled = false;
				this.button10.Enabled = false;
				this.button4.Enabled = false;
				this.button5.Enabled = false;
				this.button6.Enabled = false;
				this.button7.Enabled = false;
				this.numericUpDown1.Enabled = false;
				this.trackBar1.Enabled = false;
			}
			else
			{
				this.button1.Text = TestModWin.Button_EngCh[Class1.English_En, 5];
				this.button1.Enabled = true;
				this.button2.Enabled = false;
				this.button9.Enabled = false;
				this.button10.Enabled = false;
				this.button3.Text = TestModWin.Button_EngCh[Class1.English_En, 4];
				this.button3.Enabled = true;
			}
			this.button4.Enabled = false;
			this.button5.Enabled = false;
			this.button6.Enabled = false;
			this.button7.Enabled = false;
			this.numericUpDown1.Enabled = false;
			this.trackBar1.Enabled = false;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00038F41 File Offset: 0x00037141
		private void TimerResPro()
		{
			TestModWin.aTimer1 = new System.Timers.Timer(10000.0);
			TestModWin.aTimer1.Elapsed += this.OnTimedEvent;
			TestModWin.aTimer1.Enabled = false;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00038F7A File Offset: 0x0003717A
		private void TimeRestartPro()
		{
			TestModWin.aTimer1.Enabled = false;
			TestModWin.aTimer1.Interval = 1000.0;
			TestModWin.aTimer1.Enabled = true;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00038FAC File Offset: 0x000371AC
		private void OnTimedEvent(object source, ElapsedEventArgs e)
		{
			byte[] array = new byte[200];
			this.GbResSendTm++;
			if (this.GbResSendTm < 5)
			{
				if (this.serialPort1.IsOpen)
				{
					this.serialPort1.DiscardInBuffer();
					this.SendComDatPro1(this.CurrCommandStr, this.CurrSendByteCt, this.CurrAckByteCt);
				}
			}
			else
			{
				if (!this.GbAtLineMod)
				{
					this.serialPort1.Close();
				}
				else
				{
					this.GbAtLineMod = false;
				}
				TestModWin.aTimer1.Enabled = false;
				base.Invoke(new EventHandler(this.CtrLResAllPro));
				string text = this.MessBoxName[Class1.English_En, 4];
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00039074 File Offset: 0x00037274
		private void loadDataGridViewPro(DataGridView GridViewName, byte GridviewNum)
		{
			公共控件操作.DataGridViewResPro(GridViewName);
			DataGridViewTextBoxColumn acCode = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
			公共控件操作.DataGridViewColumnAddPro(GridViewName, dataGridViewTextBoxColumn4, TestModWin.DataGridName[Class1.English_En, 0]);
			dataGridViewTextBoxColumn4.Width = 40;
			公共控件操作.DataGridViewColumnAddPro(GridViewName, acCode, TestModWin.DataGridName[Class1.English_En, 1]);
			公共控件操作.DataGridViewColumnAddPro(GridViewName, dataGridViewTextBoxColumn, TestModWin.DataGridName[Class1.English_En, 2]);
			dataGridViewTextBoxColumn.Width = 50;
			公共控件操作.DataGridViewColumnAddPro(GridViewName, dataGridViewTextBoxColumn2, TestModWin.DataGridName[Class1.English_En, 3]);
			dataGridViewTextBoxColumn2.Width = 50;
			公共控件操作.DataGridViewColumnAddPro(GridViewName, dataGridViewTextBoxColumn3, TestModWin.DataGridName[Class1.English_En, 4]);
			dataGridViewTextBoxColumn3.Width = 140;
			if (1 == GridviewNum)
			{
				if (Class1.English_En == 1)
				{
					this.ConStrTable = this.ConStrTable11;
				}
				else
				{
					this.ConStrTable = this.ConStrTable1;
				}
				this.ConStrTableNum = this.ConStrTable1Num;
			}
			else if (2 == GridviewNum)
			{
				if (Class1.English_En == 1)
				{
					this.ConStrTable = this.ConStrTable22;
				}
				else
				{
					this.ConStrTable = this.ConStrTable2;
				}
				this.ConStrTableNum = this.ConStrTable2Num;
			}
			else if (3 == GridviewNum)
			{
				if (Class1.English_En == 1)
				{
					this.ConStrTable = this.ConStrTable33;
				}
				else
				{
					this.ConStrTable = this.ConStrTable3;
				}
				this.ConStrTableNum = this.ConStrTable3Num;
			}
			int count = this.ConStrTable.GetLength(0) - 1;
			GridViewName.Rows.Add(count);
			int num = 0;
			while ((long)num < this.ConStrTable.GetLongLength(0))
			{
				GridViewName.Rows[num].Cells[0].Value = this.ConStrTable[num, 0];
				GridViewName.Rows[num].Cells[1].Value = this.ConStrTable[num, 1];
				GridViewName.Rows[num].Cells[2].Value = this.ConStrTable[num, 2];
				GridViewName.Rows[num].Cells[3].Value = this.ConStrTable[num, 3];
				GridViewName.Rows[num].Cells[4].Value = this.ConStrTable[num, 4];
				if (num < this.ConStrTableNum[0])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.YellowGreen;
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.GreenYellow;
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.YellowGreen;
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.GreenYellow;
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.Red;
					int num2 = this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3];
					if ((num - num2) % 5 == 0)
					{
						GridViewName.Rows[num].Visible = true;
					}
					else
					{
						GridViewName.Rows[num].Visible = false;
					}
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4] + this.ConStrTableNum[5])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.RoyalBlue;
					int num2 = this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4];
					if ((num - num2) % 5 == 0)
					{
						GridViewName.Rows[num].Visible = true;
					}
					else
					{
						GridViewName.Rows[num].Visible = false;
					}
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4] + this.ConStrTableNum[5] + this.ConStrTableNum[6])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.SandyBrown;
					int num2 = this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4] + this.ConStrTableNum[5];
					if ((num - num2) % 5 == 0)
					{
						GridViewName.Rows[num].Visible = true;
					}
					else
					{
						GridViewName.Rows[num].Visible = false;
					}
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4] + this.ConStrTableNum[5] + this.ConStrTableNum[6] + this.ConStrTableNum[7])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.GreenYellow;
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4] + this.ConStrTableNum[5] + this.ConStrTableNum[6] + this.ConStrTableNum[7] + this.ConStrTableNum[7])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.YellowGreen;
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4] + this.ConStrTableNum[5] + this.ConStrTableNum[6] + this.ConStrTableNum[7] + this.ConStrTableNum[7] + this.ConStrTableNum[8])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.GreenYellow;
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4] + this.ConStrTableNum[5] + this.ConStrTableNum[6] + this.ConStrTableNum[7] + this.ConStrTableNum[7] + this.ConStrTableNum[8] + this.ConStrTableNum[9])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.YellowGreen;
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4] + this.ConStrTableNum[5] + this.ConStrTableNum[6] + this.ConStrTableNum[7] + this.ConStrTableNum[7] + this.ConStrTableNum[8] + this.ConStrTableNum[9] + this.ConStrTableNum[10])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.GreenYellow;
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4] + this.ConStrTableNum[5] + this.ConStrTableNum[6] + this.ConStrTableNum[7] + this.ConStrTableNum[7] + this.ConStrTableNum[8] + this.ConStrTableNum[9] + this.ConStrTableNum[10] + this.ConStrTableNum[11])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.YellowGreen;
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4] + this.ConStrTableNum[5] + this.ConStrTableNum[6] + this.ConStrTableNum[7] + this.ConStrTableNum[7] + this.ConStrTableNum[8] + this.ConStrTableNum[9] + this.ConStrTableNum[10] + this.ConStrTableNum[11] + this.ConStrTableNum[12])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.GreenYellow;
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4] + this.ConStrTableNum[5] + this.ConStrTableNum[6] + this.ConStrTableNum[7] + this.ConStrTableNum[7] + this.ConStrTableNum[8] + this.ConStrTableNum[9] + this.ConStrTableNum[10] + this.ConStrTableNum[11] + this.ConStrTableNum[12] + this.ConStrTableNum[13])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.YellowGreen;
					GridViewName.Rows[num].Visible = false;
				}
				else if (num < this.ConStrTableNum[0] + this.ConStrTableNum[1] + this.ConStrTableNum[2] + this.ConStrTableNum[3] + this.ConStrTableNum[4] + this.ConStrTableNum[5] + this.ConStrTableNum[6] + this.ConStrTableNum[7] + this.ConStrTableNum[7] + this.ConStrTableNum[8] + this.ConStrTableNum[9] + this.ConStrTableNum[10] + this.ConStrTableNum[11] + this.ConStrTableNum[12] + this.ConStrTableNum[13] + this.ConStrTableNum[14])
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.GreenYellow;
					GridViewName.Rows[num].Visible = false;
				}
				else
				{
					GridViewName.Rows[num].Cells[0].Style.BackColor = Color.YellowGreen;
				}
				num++;
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00039D54 File Offset: 0x00037F54
		private void load_GroupBox1Pro()
		{
			this.tabPage1.Text = "150M";
			this.loadDataGridViewPro(this.dataGridView1, 1);
			this.tabPage2.Text = "230M";
			this.loadDataGridViewPro(this.dataGridView2, 2);
			this.tabPage3.Text = "450M";
			this.loadDataGridViewPro(this.dataGridView3, 3);
			this.ConStrTable = this.ConStrTable1;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00039DCC File Offset: 0x00037FCC
		private void load_GroupBox3Pro()
		{
			this.groupBox3.Text = "";
			this.numericUpDown1.Minimum = 0m;
			this.numericUpDown1.Maximum = 255m;
			this.numericUpDown1.Increment = 1m;
			this.numericUpDown1.Enabled = false;
			this.trackBar1.Minimum = 0;
			this.trackBar1.Maximum = 255;
			this.trackBar1.SmallChange = 1;
			this.trackBar1.Enabled = false;
			this.button4.Text = TestModWin.Button_EngCh[Class1.English_En, 0];
			this.button5.Text = TestModWin.Button_EngCh[Class1.English_En, 1];
			this.button6.Text = TestModWin.Button_EngCh[Class1.English_En, 2];
			this.button7.Text = TestModWin.Button_EngCh[Class1.English_En, 3];
			this.button4.Enabled = false;
			this.button5.Enabled = false;
			this.button6.Enabled = false;
			this.button7.Enabled = false;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00039F10 File Offset: 0x00038110
		private void load_GroupBox4Pro()
		{
			this.groupBox4.Text = "";
			this.label1.Text = TestModWin.Button_EngCh[Class1.English_En, 13];
			this.button3.Text = TestModWin.Button_EngCh[Class1.English_En, 4];
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00039F68 File Offset: 0x00038168
		private void load_GroupBox5Pro()
		{
			this.groupBox5.Text = "";
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00039F7C File Offset: 0x0003817C
		private void load_GroupBox6Pro()
		{
			this.groupBox6.Text = "";
			this.button1.Text = TestModWin.Button_EngCh[Class1.English_En, 5];
			this.button1.Enabled = true;
			this.button2.Text = TestModWin.Button_EngCh[Class1.English_En, 6];
			this.button2.Enabled = false;
			this.button9.Text = TestModWin.Button_EngCh[Class1.English_En, 7];
			this.button9.Enabled = false;
			this.button8.Text = TestModWin.Button_EngCh[Class1.English_En, 8];
			this.button8.Enabled = true;
			this.button10.Text = TestModWin.Button_EngCh[Class1.English_En, 9];
			this.button10.Enabled = false;
			this.button11.Text = TestModWin.Button_EngCh[Class1.English_En, 10];
			this.button11.Enabled = true;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0003A094 File Offset: 0x00038294
		private void LookCurComNo()
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			try
			{
				int i;
				for (i = 0; i < this.comboBox1.Items.Count; i++)
				{
					if (this.WriteDataBuf[0] == this.comboBox1.Items[i].ToString())
					{
						break;
					}
				}
				if (i >= this.comboBox1.Items.Count)
				{
					this.comboBox1.SelectedIndex = 0;
				}
				else
				{
					this.comboBox1.SelectedIndex = i;
				}
			}
			catch
			{
				string text2 = this.MessBoxName[Class1.English_En, 17];
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0003A17C File Offset: 0x0003837C
		private void GetCurComNo()
		{
			string text = this.comboBox1.Text;
			if (text != "")
			{
				text = text.Substring(3, text.Length - 3);
				this.CurrentCom = Convert.ToInt32(text, 10);
			}
			else
			{
				string text2 = this.MessBoxName[Class1.English_En, 17];
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0003A1E0 File Offset: 0x000383E0
		public void LoadFileDataDisPro()
		{
			this.GiFilePathName = Class1.MainFilePath + "TestModDef.icf";
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			string text2 = "";
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			for (int i = 0; i < this.ConTestWriteDataTm; i++)
			{
				string text3 = this.WriteDataBuf[i + 3];
				string a = text3.Substring(0, 1);
				if (a == "\n" || a == "n")
				{
					text2 += text3.Substring(7, text3.Length - 7);
				}
				else
				{
					text2 += text3.Substring(6, text3.Length - 6);
				}
			}
			this.DisDatatoGridViewXX(3, text2);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0003A2CC File Offset: 0x000384CC
		private void TestModWin_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.comboBox4.SelectedIndex = 1;
			this.OnlyOneLine = true;
			this.TabControlBuf[0] = 0;
			this.TabControlBuf[1] = 1;
			this.TabControlBuf[2] = 2;
			this.TimerResPro();
			this.groupBox2.Text = "";
			this.load_GroupBox1Pro();
			this.load_GroupBox3Pro();
			this.load_GroupBox4Pro();
			this.load_GroupBox5Pro();
			this.load_GroupBox6Pro();
			Class1.GetTestDefFilePro(this.GiFilePathName);
			this.comboBox1.Text = "COM" + this.CurrentCom;
			this.comboBox1.Enabled = false;
			this.LoadFileDataDisPro();
			this.CurrtabControl = 0;
			if (Class1.GbAutoWriteEn)
			{
				this.button1_Click(sender, e);
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0003A3BC File Offset: 0x000385BC
		private string GetDataFromGridViewX(int Col, string[,] ConStrTableX, DataGridView DataGridViewName, int lenght)
		{
			string text = "";
			int i = 0;
			int num;
			while ((long)i < ConStrTableX.GetLongLength(0))
			{
				string text2;
				try
				{
					text2 = DataGridViewName.Rows[i].Cells[Col].Value.ToString();
				}
				catch
				{
					text2 = "";
				}
				num = Convert.ToInt32(text2, 10);
				text2 = Class1.DataToHexStr((long)num);
				text += text2;
				i++;
			}
			num = 2 * lenght * Class1.ConOneRowDatCt;
			if (text.Length < num)
			{
				num -= text.Length;
				for (i = 0; i < num; i++)
				{
					text += "0";
				}
			}
			return text;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0003A494 File Offset: 0x00038694
		private string GetDataFromGridView(int Col)
		{
			string str = this.GetDataFromGridViewX(Col, this.ConStrTable1, this.dataGridView1, this.ConTestBand1Tm);
			str += this.GetDataFromGridViewX(Col, this.ConStrTable2, this.dataGridView2, this.ConTestBand2Tm);
			return str + this.GetDataFromGridViewX(Col, this.ConStrTable3, this.dataGridView3, this.ConTestBand3Tm);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0003A508 File Offset: 0x00038708
		private void SavDefDataPro()
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.ConOneRowDatCt * 2;
			for (int i = 0; i < this.ConTestWriteDataTm; i++)
			{
				string text2 = this.WriteDataBuf[i + 3];
				string a = text2.Substring(0, 1);
				if (a == "\n" || a == "n")
				{
					text2 = text2.Substring(0, 7);
				}
				else
				{
					text2 = text2.Substring(0, 6);
				}
				string str = this.GiDefDataBuf.Substring(i * num, num);
				this.WriteDataBuf[i + 3] = text2 + str;
			}
			Class1.SaveFileDataPro(this.GiFilePathName, this.WriteDataBuf);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0003A600 File Offset: 0x00038800
		private void SavCurComPro()
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			this.WriteDataBuf[0] = this.comboBox1.Text;
			Class1.SaveFileDataPro(this.GiFilePathName, this.WriteDataBuf);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0003A658 File Offset: 0x00038858
		public void SaveDataFile(string FileNameTemp)
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			string[] strData = text.Split(new char[]
			{
				'\r'
			});
			Class1.SaveFileDataPro(FileNameTemp, strData);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0003A68E File Offset: 0x0003888E
		private void SaveDialogFilePro()
		{
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0003A694 File Offset: 0x00038894
		private void button3_Click(object sender, EventArgs e)
		{
			if (this.GbTestMod)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.RestoreDirectory = true;
				saveFileDialog.Filter = "（*.test）|*.test|（*.*）|*.*";
				saveFileDialog.FileName = "TestData";
				if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
				{
					this.GiCurrDataBuf = this.GetDataFromGridView(2);
					this.DisDatatoGridViewXX(3, this.GiCurrDataBuf);
					this.GiDefDataBuf = this.GiCurrDataBuf;
					this.SavDefDataPro();
					string giFilePathName = this.GiFilePathName;
					string fileName = saveFileDialog.FileName;
					if (giFilePathName != fileName)
					{
						this.SaveDataFile(fileName);
					}
					else
					{
						string text = this.MessBoxName[Class1.English_En, 18];
					}
				}
			}
			else
			{
				this.comboBox1.Items.Clear();
				for (int i = 1; i <= 64; i++)
				{
					try
					{
						string item = "COM" + i;
						this.serialPort1.PortName = "COM" + i;
						this.serialPort1.Open();
						this.serialPort1.Close();
						this.comboBox1.Items.Add(item);
					}
					catch
					{
					}
				}
				this.LookCurComNo();
				this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
				this.comboBox1.Visible = true;
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0003A828 File Offset: 0x00038A28
		private byte OpenWkorkComPro()
		{
			byte result;
			try
			{
				this.serialPort1.BaudRate = Convert.ToInt32(this.BaudRadio, 10);
				this.serialPort1.PortName = "COM" + this.CurrentCom;
				this.serialPort1.Open();
				result = 1;
			}
			catch
			{
				string arg = this.MessBoxName[Class1.English_En, 0];
				string arg2 = this.MessBoxName[Class1.English_En, 1];
				MessageBox.Show(arg + this.CurrentCom + arg2, "RadioName");
				result = 0;
			}
			return result;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0003A8DC File Offset: 0x00038ADC
		private void ComuDis(object sender, EventArgs e)
		{
			string comTempStr = this.ComTempStr;
			this.listBox1.Items.Add(comTempStr);
			this.listBox1.SelectedIndex = this.listBox1.Items.Count - 1;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0003A924 File Offset: 0x00038B24
		private void SendComDatPro1(string TempStr, byte SendByteCt, byte AckByteCt)
		{
			byte[] array = new byte[(int)SendByteCt];
			try
			{
				this.ComTempStr = "TX: " + TempStr;
				for (int i = 0; i < (int)SendByteCt; i++)
				{
					string value = TempStr.Substring(2 * i, 2);
					array[i] = Convert.ToByte(value, 16);
				}
				this.SendByte = 0;
				if (Class1.GbOnlyOneLine)
				{
					this.SendByte = (int)SendByteCt;
				}
				this.serialPort1.ReceivedBytesThreshold = (int)AckByteCt + this.SendByte;
				this.serialPort1.Write(array, 0, (int)SendByteCt);
				this.TimeRestartPro();
				base.Invoke(new EventHandler(this.ComuDis));
			}
			catch
			{
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0003A9E4 File Offset: 0x00038BE4
		private void SendComDatPro(string TempStr, int SendByteCt, int AckByteCt)
		{
			byte[] array = new byte[SendByteCt];
			try
			{
				Thread.Sleep(this.GbCommDelay);
				this.ComTempStr = "TX: " + TempStr;
				base.Invoke(new EventHandler(this.ComuDis));
				for (int i = 0; i < SendByteCt; i++)
				{
					string value = TempStr.Substring(2 * i, 2);
					array[i] = Convert.ToByte(value, 16);
				}
				this.SendByte = 0;
				for (int j = 0; j < 80; j++)
				{
					this.RxBuffer[j] = 0;
				}
				if (Class1.GbOnlyOneLine)
				{
					this.SendByte = SendByteCt;
				}
				this.serialPort1.ReceivedBytesThreshold = AckByteCt + this.SendByte;
				this.serialPort1.Write(array, 0, SendByteCt);
				this.TimeRestartPro();
			}
			catch
			{
				string text = this.MessBoxName[Class1.English_En, 2] + this.CommuCt;
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0003AAF4 File Offset: 0x00038CF4
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				this.numericUpDown2.Visible = false;
				this.numericUpDown3.Visible = false;
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.button1.Enabled = false;
					this.GbCommDelay = (int)Convert.ToInt16(this.textBox1.Text, 10);
					Thread.Sleep(200);
					if (this.GbTestMod)
					{
						this.GbTestMod = false;
						this.CommuItem = 1;
						this.listBox1.Items.Add("/**********************退出测试模式*************************/");
						this.SendComDatPro("FEFEEEEFF155563838000000FD", 13, 7);
					}
					else
					{
						this.CommuItem = 0;
						this.CommuCt = 0;
						this.GiCurrDataBuf = "";
						this.IicAddress = this.ConTetBegAdd;
						this.listBox1.Items.Clear();
						this.listBox1.Items.Add("/**********************进入测试模式*************************/");
						this.SendComDatPro("FEFEEEEFF055563838000000FD", 13, 7);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0003AC2C File Offset: 0x00038E2C
		private byte GetDataTxRxBytePro(int TxRxCt)
		{
			int num = 13 + TxRxCt;
			return (byte)num;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0003AC4C File Offset: 0x00038E4C
		private void SendReadDatAddComPro()
		{
			if ((int)this.CommuCt <= this.ConTestReadDataTm)
			{
				string str = Class1.DataToStrPro((long)this.IicAddress, 8) + Class1.DataToStrPro((long)this.ConOneTmReadCt, 4);
				string tempStr = "FEFEEEEFEB" + str + "FD";
				int dataTxRxBytePro = (int)this.GetDataTxRxBytePro(this.ConOneTmReadCt);
				this.SendComDatPro(tempStr, 12, dataTxRxBytePro);
				this.IicAddress += this.ConOneTmReadCt;
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0003ACCC File Offset: 0x00038ECC
		private void SendReadAdjDatComPro()
		{
			string str = Class1.StrHexAutoAdd0Pro((long)this.IicAddress, 8);
			string tempStr = "FEFEEEEFEB" + str + "0001FD";
			byte dataTxRxBytePro = this.GetDataTxRxBytePro(1);
			this.SendComDatPro(tempStr, 12, (int)dataTxRxBytePro);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0003AD0C File Offset: 0x00038F0C
		private string GetChkSum_AddrPro(string TempStr1)
		{
			byte[] array = new byte[this.ConOneTmWriteCt + 3];
			string[] array2 = new string[this.ConOneTmWriteCt + 3];
			int i;
			for (i = 0; i < this.ConOneTmWriteCt + 3; i++)
			{
				array2[i] = TempStr1.Substring(2 * i, 2);
			}
			for (i = 0; i < this.ConOneTmWriteCt + 3; i++)
			{
				array[i] = Convert.ToByte(array2[i], 16);
			}
			byte b = Class1.GetChkSumPro(array);
			i = 256 - (int)b;
			b = (byte)i;
			TempStr1 = Class1.DataToHexStr((long)((ulong)b));
			return TempStr1;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0003ADA4 File Offset: 0x00038FA4
		private void SendWriteDatAddComPro1(int Temp, int BegLine)
		{
			if ((int)this.CommuCt <= Temp)
			{
				string text = this.WriteDataBuf[(int)(this.CommuCt + 2) + BegLine];
				string text2;
				if (this.GbWRCurreDataEn)
				{
					int num = (int)this.CommuCt + BegLine - 1;
					int num2 = Class1.ConOneRowDatCt * 2;
					text2 = this.GiCurrDataBuf.Substring(num * num2, num2);
				}
				else if (text.Substring(0, 1) == "\n" || text.Substring(0, 1) == "n")
				{
					text2 = text.Substring(7, text.Length - 7);
				}
				else
				{
					text2 = text.Substring(6, text.Length - 6);
				}
				this.GiDefDataBuf += text2;
				int num3 = this.GiDefDataBuf.Length / 2;
				text = Class1.StrHexAutoAdd0Pro((long)this.IicAddress, 8);
				int length = text2.Length;
				text += Class1.StrHexAutoAdd0Pro((long)(length / 2), 4);
				text += text2;
				text += this.GetChkSum_AddrPro(text);
				text2 = "FEFEEEEFE4" + text + "FD";
				text2 = Class1.Chga_z_ToA_Z(text2);
				byte dataTxRxBytePro = this.GetDataTxRxBytePro(this.ConOneTmWriteCt);
				this.SendComDatPro(text2, (int)dataTxRxBytePro, 7);
				this.IicAddress += this.ConOneTmWriteCt;
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0003AF18 File Offset: 0x00039118
		private void SendWriteDatAddComPro()
		{
			this.SendWriteDatAddComPro1(this.ConTestWriteDataTm, 0);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0003AF2C File Offset: 0x0003912C
		private void SendWriteDatAddComPro2()
		{
			int num = this.TabControlBuf[this.CurrtabControl];
			if (num == 0)
			{
				this.SendWriteDatAddComPro1(this.ConTestBand1Tm, 0);
			}
			else if (num == 1)
			{
				this.SendWriteDatAddComPro1(this.ConTestBand2Tm, this.ConTestBand1Tm);
			}
			else if (num == 2)
			{
				this.SendWriteDatAddComPro1(this.ConTestBand3Tm, this.ConTestBand1Tm + this.ConTestBand2Tm);
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0003AFAE File Offset: 0x000391AE
		private void ControlResPro()
		{
			TestModWin.aTimer1.Enabled = false;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0003AFC0 File Offset: 0x000391C0
		private void DisOneDatatoGridView(int Col, string StrTemp, int GridViewNum)
		{
			try
			{
				switch (GridViewNum)
				{
				case 0:
				{
					int num = 0;
					while ((long)num < this.ConStrTable1.GetLongLength(0))
					{
						string value = StrTemp.Substring(2 * num, 2);
						int num2 = Convert.ToInt32(value, 16);
						this.dataGridView1.Rows[num].Cells[Col].Value = num2.ToString();
						num++;
					}
					break;
				}
				case 1:
				{
					int num = 0;
					while ((long)num < this.ConStrTable2.GetLongLength(0))
					{
						string value = StrTemp.Substring(2 * num, 2);
						int num2 = Convert.ToInt32(value, 16);
						this.dataGridView2.Rows[num].Cells[Col].Value = num2.ToString();
						num++;
					}
					break;
				}
				case 2:
				{
					int num = 0;
					while ((long)num < this.ConStrTable3.GetLongLength(0))
					{
						string value = StrTemp.Substring(2 * num, 2);
						int num2 = Convert.ToInt32(value, 16);
						this.dataGridView3.Rows[num].Cells[Col].Value = num2.ToString();
						num++;
					}
					break;
				}
				}
			}
			catch
			{
				MessageBox.Show("表格列" + Col + "数据异常", Class1.RadioName);
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0003B150 File Offset: 0x00039350
		private void DisDatatoGridViewXX(int Col, string StrTemp)
		{
			try
			{
				this.DisOneDatatoGridView(Col, StrTemp, 0);
				StrTemp = StrTemp.Substring(2 * Class1.ConOneRowDatCt * this.ConTestBand1Tm, StrTemp.Length - 2 * Class1.ConOneRowDatCt * this.ConTestBand1Tm);
				this.DisOneDatatoGridView(Col, StrTemp, 1);
				StrTemp = StrTemp.Substring(2 * Class1.ConOneRowDatCt * this.ConTestBand2Tm, 2 * Class1.ConOneRowDatCt * this.ConTestBand3Tm);
				this.DisOneDatatoGridView(Col, StrTemp, 2);
			}
			catch
			{
				MessageBox.Show("表格列" + Col + "数据异常", Class1.RadioName);
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0003B208 File Offset: 0x00039408
		private void SetCommuFailPro()
		{
			this.ComFail = true;
			base.Invoke(new EventHandler(this.CtrLResAllPro));
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0003B228 File Offset: 0x00039428
		private void DisplayText(object sender, EventArgs e)
		{
			string text = "";
			this.ComFail = false;
			try
			{
				this.TimeRestartPro();
				string text2;
				for (int i = 0; i < this.serialPort1.ReceivedBytesThreshold; i++)
				{
					text2 = Class1.DataToHexStr((long)((ulong)this.RxBuffer[i]));
					text += text2;
				}
				text = Class1.Chga_z_ToA_Z(text);
				this.ComTempStr = "RX: " + text;
				base.Invoke(new EventHandler(this.ComuDis));
				text = text.Substring(2 * this.SendByte, text.Length - 2 * this.SendByte);
				text2 = text.Substring(text.Length - 2, 2);
				if (text2 != "FD")
				{
					this.SetCommuFailPro();
				}
				switch (this.CommuItem)
				{
				case 0:
					if (0 == this.CommuCt)
					{
						text2 = text.Substring(0, 14);
						if (text2 == "FEFEEFEEE600FD")
						{
							this.CommuCt += 1;
							this.IicAddress = this.ConTetBegAdd;
						}
						else
						{
							this.SetCommuFailPro();
							if (this.ComFail)
							{
								MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
							}
						}
					}
					else
					{
						text2 = text.Substring(0, 10);
						if (text2 == "FEFEEFEEE4")
						{
							text2 = text.Substring(22, text.Length - 26);
							this.GiCurrDataBuf += text2;
							this.CommuCt += 1;
							if ((int)this.CommuCt > this.ConTestReadDataTm)
							{
								this.GbTestMod = true;
								this.DisDatatoGridViewXX(2, this.GiCurrDataBuf);
								TestModWin.aTimer1.Enabled = false;
								this.button1.Text = "退出测试模式";
								this.button1.Enabled = true;
								this.button9.Enabled = true;
								this.button10.Enabled = true;
								this.button2.Enabled = true;
								this.button3.Text = "保存为默认值";
								this.GbAtLineMod = false;
								this.dataGridView1.Focus();
							}
						}
						else
						{
							this.SetCommuFailPro();
							if (this.ComFail)
							{
								MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
							}
						}
					}
					break;
				case 1:
					text2 = text.Substring(0, 14);
					if (text2 == "FEFEEFEEE600FD")
					{
						TestModWin.aTimer1.Enabled = false;
						base.Invoke(new EventHandler(this.CtrLResAllPro));
						this.GbAtLineMod = false;
						this.button1.Focus();
					}
					else
					{
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				case 2:
					text2 = text.Substring(0, 14);
					if (text2 == "FEFEEFEEE600FD")
					{
						this.CommuCt += 1;
						if ((int)this.CommuCt > this.ConTestWriteDataTm + 2)
						{
							this.DisDatatoGridViewXX(2, this.GiDefDataBuf);
							TestModWin.aTimer1.Enabled = false;
							this.GbAtLineMod = false;
							this.GbTestMod = false;
							base.Invoke(new EventHandler(this.CtrLResAllPro));
							this.dataGridView1.Focus();
						}
					}
					else
					{
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				case 3:
					text2 = text.Substring(0, 14);
					if (text2 == "FEFEEFEEE600FD")
					{
						TestModWin.aTimer1.Enabled = false;
						this.button4.Enabled = true;
						this.button5.Enabled = true;
						this.button6.Enabled = true;
						this.numericUpDown1.Enabled = true;
						this.trackBar1.Enabled = true;
						this.button7.Enabled = false;
						this.numericUpDown1.Value = this.CurrAdjData;
						this.trackBar1.Value = this.CurrAdjData;
						this.GbAtLineMod = false;
						this.trackBar1.Focus();
					}
					else
					{
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				case 4:
					text2 = text.Substring(0, 14);
					if (text2 == "FEFEEFEEE600FD")
					{
						this.CommuCt += 1;
						if (this.CommuCt > 1)
						{
							TestModWin.aTimer1.Enabled = false;
							this.button4.Enabled = false;
							this.button5.Enabled = false;
							this.button6.Enabled = false;
							this.button7.Enabled = false;
							this.numericUpDown1.Enabled = false;
							this.trackBar1.Enabled = false;
							this.GbAtLineMod = false;
							this.dataGridView1.Focus();
							int num = this.TabControlBuf[this.CurrtabControl];
							if (num == 0)
							{
								this.dataGridView1[2, this.CurrAdjItem].Value = this.CurrAdjData;
								this.dataGridView1.Focus();
							}
							else if (num == 1)
							{
								this.dataGridView2[2, this.CurrAdjItem].Value = this.CurrAdjData;
								this.dataGridView2.Focus();
							}
							else if (num == 2)
							{
								this.dataGridView3[2, this.CurrAdjItem].Value = this.CurrAdjData;
								this.dataGridView3.Focus();
							}
						}
						else
						{
							this.numericUpDown1.Value = this.CurrAdjData;
							this.trackBar1.Value = this.CurrAdjData;
						}
					}
					else
					{
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				case 5:
					text2 = text.Substring(0, 14);
					if (text2 == "FEFEEFEEE600FD")
					{
						TestModWin.aTimer1.Enabled = false;
						this.button6.Enabled = false;
						this.button7.Enabled = true;
						this.GbAtLineMod = false;
					}
					else
					{
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				case 6:
					text2 = text.Substring(0, 14);
					if (text2 == "FEFEEFEEE600FD")
					{
						TestModWin.aTimer1.Enabled = false;
						this.button7.Enabled = false;
						this.button6.Enabled = true;
						this.GbAtLineMod = false;
					}
					else
					{
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				case 7:
					if (0 == this.CommuCt)
					{
						text2 = text.Substring(0, 14);
						if (text2 == "FEFEEFEEE600FD")
						{
							this.CommuCt += 1;
							int num = this.TabControlBuf[this.CurrtabControl];
							if (num == 0)
							{
								this.IicAddress = this.ConTetBegAdd + this.CurrAdjItem;
							}
							else if (num == 1)
							{
								this.IicAddress = this.ConTetBegAdd + this.CurrAdjItem + 32 * this.ConTestBand1Tm;
							}
							else if (num == 2)
							{
								this.IicAddress = this.ConTetBegAdd + this.CurrAdjItem + 32 * this.ConTestBand1Tm + 32 * this.ConTestBand2Tm;
							}
						}
						else
						{
							this.SetCommuFailPro();
							if (this.ComFail)
							{
								MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
							}
						}
					}
					else
					{
						text2 = text.Substring(0, 10);
						if (text2 == "FEFEEFEEE4")
						{
							text2 = text.Substring(10, text.Length - 12);
							text2 = text2.Substring(12, text2.Length - 14);
							this.CommuCt += 1;
							if (this.CommuCt > 1)
							{
								int num2 = Convert.ToInt32(text2, 16);
								int num = this.TabControlBuf[this.CurrtabControl];
								if (num == 0)
								{
									this.dataGridView1[2, this.CurrAdjItem].Value = num2.ToString();
								}
								else if (num == 1)
								{
									this.dataGridView2[2, this.CurrAdjItem].Value = num2.ToString();
								}
								else if (num == 2)
								{
									this.dataGridView3[2, this.CurrAdjItem].Value = num2.ToString();
								}
								TestModWin.aTimer1.Enabled = false;
								this.button4.Enabled = false;
								this.button5.Enabled = false;
								this.button6.Enabled = false;
								this.button7.Enabled = false;
								this.numericUpDown1.Enabled = false;
								this.trackBar1.Enabled = false;
								this.GbAtLineMod = false;
							}
						}
						else
						{
							this.SetCommuFailPro();
							if (this.ComFail)
							{
								MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
							}
						}
					}
					break;
				case 8:
					text2 = text.Substring(0, 14);
					if (text2 == "FEFEEFEEE600FD")
					{
						this.CommuCt += 1;
						if ((int)this.CommuCt > this.GiTestWriteDataTm + 2)
						{
							this.DisOneDatatoGridView(2, this.GiDefDataBuf, this.tabControl1.SelectedIndex);
							TestModWin.aTimer1.Enabled = false;
							this.GbAtLineMod = false;
							this.GbTestMod = false;
							base.Invoke(new EventHandler(this.CtrLResAllPro));
							this.dataGridView1.Focus();
						}
					}
					else
					{
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				}
			}
			catch
			{
				this.SetCommuFailPro();
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0003BEC4 File Offset: 0x0003A0C4
		private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			int bytesToRead = this.serialPort1.BytesToRead;
			if (this.serialPort1.ReceivedBytesThreshold == bytesToRead)
			{
				this.serialPort1.Read(this.RxBuffer, 0, this.serialPort1.ReceivedBytesThreshold);
				this.GbAtLineMod = true;
				base.Invoke(new EventHandler(this.DisplayText));
				if (this.ComFail)
				{
					this.serialPort1.Close();
				}
				else if (!this.GbAtLineMod)
				{
					this.GbItemAjdEn = false;
					this.serialPort1.Close();
					if (Class1.GbAutoWriteEn && 0 == this.CommuItem)
					{
						base.Invoke(new EventHandler(this.button2_Click));
					}
					else if (Class1.GbAutoWriteEn && 2 == this.CommuItem)
					{
						base.Invoke(new EventHandler(this.button8_Click));
					}
				}
				else
				{
					this.GbAtLineMod = false;
					switch (this.CommuItem)
					{
					case 0:
						this.SendReadDatAddComPro();
						break;
					case 2:
						if ((int)this.CommuCt == this.ConTestWriteDataTm + 1)
						{
							this.SendComDatPro("FEFEEEEFF755563838000000FD", 13, 7);
						}
						else if ((int)this.CommuCt == this.ConTestWriteDataTm + 2)
						{
							this.SendComDatPro("FEFEEEEFF155563838000000FD", 13, 7);
						}
						else
						{
							this.SendWriteDatAddComPro();
						}
						break;
					case 4:
						if (this.CommuCt == 1)
						{
							this.SendComDatPro("FEFEEEEFF355563838093039FD", 13, 7);
						}
						break;
					case 7:
						if (this.CommuCt == 1)
						{
							this.SendReadAdjDatComPro();
						}
						break;
					case 8:
						if ((int)this.CommuCt == this.GiTestWriteDataTm + 1)
						{
							this.SendComDatPro("FEFEEEEFF755563838000000FD", 13, 7);
						}
						else if ((int)this.CommuCt == this.GiTestWriteDataTm + 2)
						{
							this.SendComDatPro("FEFEEEEFF155563838000000FD", 13, 7);
						}
						else
						{
							this.SendWriteDatAddComPro2();
						}
						break;
					}
				}
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0003C10C File Offset: 0x0003A30C
		private void button2_Click(object sender, EventArgs e)
		{
			try
			{
				this.numericUpDown2.Visible = false;
				this.numericUpDown3.Visible = false;
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.GbCommDelay = (int)Convert.ToInt16(this.textBox1.Text, 10);
					this.CommuCt = 0;
					this.CommuItem = 2;
					Thread.Sleep(200);
					if (Class1.GbAutoWriteEn)
					{
						Thread.Sleep(300);
					}
					this.GbWRCurreDataEn = false;
					this.GiDefDataBuf = "";
					this.IicAddress = this.ConTetBegAdd;
					this.listBox1.Items.Add("/**********************批写测试模式*************************/");
					this.SendComDatPro("FEFEEEEFF255563838000000FD", 13, 7);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0003C1F4 File Offset: 0x0003A3F4
		private void button6_Click(object sender, EventArgs e)
		{
			try
			{
				this.numericUpDown2.Visible = false;
				this.numericUpDown3.Visible = false;
				byte b = this.OpenWkorkComPro();
				Thread.Sleep(200);
				if (b != 0)
				{
					string text = this.GetAdjItemDataPro1(this.numericUpDown1.Value.ToString());
					text = "FEFEEEEFF4555638" + text + "FD";
					this.CommuItem = 5;
					this.listBox1.Items.Add("/**** PTT  发射  *************************/");
					this.SendComDatPro(text, 13, 7);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0003C2AC File Offset: 0x0003A4AC
		private void button7_Click(object sender, EventArgs e)
		{
			try
			{
				this.numericUpDown2.Visible = false;
				this.numericUpDown3.Visible = false;
				byte b = this.OpenWkorkComPro();
				Thread.Sleep(200);
				if (b != 0)
				{
					string text = this.GetAdjItemDataPro1(this.numericUpDown1.Value.ToString());
					text = "FEFEEEEFF5555638" + text + "FD";
					this.CommuItem = 6;
					this.listBox1.Items.Add("/**** PTT  取消发射  *************************/");
					this.SendComDatPro(text, 13, 7);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0003C364 File Offset: 0x0003A564
		private void button4_Click(object sender, EventArgs e)
		{
			this.numericUpDown2.Visible = false;
			this.numericUpDown3.Visible = false;
			if (!this.GbItemAjdEn)
			{
				try
				{
					byte b = this.OpenWkorkComPro();
					Thread.Sleep(200);
					if (b != 0)
					{
						this.CommuItem = 4;
						this.CommuCt = 1;
						this.listBox1.Items.Add("/**********************退出当前调试选项*************************/");
						this.SendComDatPro("FEFEEEEFF355563838093039FD", 13, 7);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0003C40C File Offset: 0x0003A60C
		private void button5_Click(object sender, EventArgs e)
		{
			string str = "";
			this.numericUpDown2.Visible = false;
			this.numericUpDown3.Visible = false;
			DataGridView dataGridViewName = this.dataGridView1;
			try
			{
				byte b = this.OpenWkorkComPro();
				Thread.Sleep(200);
				if (b != 0)
				{
					this.CommuItem = 4;
					this.CommuCt = 0;
					int num = this.TabControlBuf[this.CurrtabControl];
					if (num == 0)
					{
						dataGridViewName = this.dataGridView1;
						str = "30";
					}
					else if (num == 1)
					{
						dataGridViewName = this.dataGridView2;
						str = "31";
					}
					else if (num == 2)
					{
						dataGridViewName = this.dataGridView3;
						str = "32";
					}
					string text = this.GetAdjItemDataPro(dataGridViewName);
					text = "FEFEEEEFFA5556" + str + text + "FD";
					this.listBox1.Items.Add("/**********************退出当前调试选项*************************/");
					this.SendComDatPro(text, 13, 7);
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0003C534 File Offset: 0x0003A734
		private string GetAdjItemDataPro1(string StrTemp)
		{
			try
			{
				this.CurrAdjData = Convert.ToInt32(StrTemp, 10);
			}
			catch
			{
				MessageBox.Show("GetAdjItemDataPro1_数据非法", Class1.RadioName);
				this.CurrAdjData = 0;
			}
			StrTemp = Class1.StrHexAutoAdd0Pro((long)this.CurrAdjItem, 4);
			string text = Class1.DataToHexStr((long)this.CurrAdjData);
			text = Class1.StrToAscii(text);
			StrTemp += text;
			return StrTemp;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0003C5B4 File Offset: 0x0003A7B4
		private string GetAdjItemDataPro(DataGridView dataGridViewName)
		{
			int index = dataGridViewName.CurrentRow.Index;
			string strTemp = dataGridViewName[2, index].Value.ToString();
			this.CurrAdjItem = index;
			return this.GetAdjItemDataPro1(strTemp);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0003C5F8 File Offset: 0x0003A7F8
		private void EntItemComAllPro(DataGridView dataGridViewName, int dataGridnum)
		{
			string str = "";
			if (this.GbTestMod)
			{
				try
				{
					byte b = this.OpenWkorkComPro();
					Thread.Sleep(200);
					if (b != 0)
					{
						int index = dataGridViewName.CurrentRow.Index;
						if (dataGridnum == 0)
						{
							str = "30";
							this.ConStrTable = this.ConStrTable1;
						}
						else if (dataGridnum == 1)
						{
							str = "31";
							this.ConStrTable = this.ConStrTable2;
						}
						else if (dataGridnum == 2)
						{
							str = "32";
							this.ConStrTable = this.ConStrTable3;
						}
						string text = this.GetAdjItemDataPro(dataGridViewName);
						text = "FEFEEEEFFA5556" + str + text + "FD";
						if (this.ConStrTable[this.CurrAdjItem, 5] == "是")
						{
							this.CommuItem = 7;
							this.CommuCt = 0;
							this.listBox1.Items.Add(string.Concat(new object[]
							{
								"/****相应调试选项:  ",
								this.CurrAdjItem,
								"  调试数值:  ",
								this.CurrAdjData,
								"  *************************/"
							}));
						}
						else
						{
							this.CommuItem = 3;
							this.listBox1.Items.Add(string.Concat(new object[]
							{
								"/****相应调试选项:  ",
								this.CurrAdjItem,
								"  调试数值:  ",
								this.CurrAdjData,
								"  *************************/"
							}));
						}
						this.SendComDatPro(text, 13, 7);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0003C7F4 File Offset: 0x0003A9F4
		private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			int index = this.dataGridView1.CurrentRow.Index;
			if (index >= this.ConStrTable1ListNum[2] && index < this.ConStrTable1ListNum[3])
			{
				this.EntItemComAllPro(this.dataGridView1, 0);
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0003C841 File Offset: 0x0003AA41
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.GetCurComNo();
			this.SavCurComPro();
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0003C854 File Offset: 0x0003AA54
		private void numericUpDown1_ValueChanged(object sender, EventArgs e)
		{
			string str = "";
			if (!(this.numericUpDown1.Value == this.CurrAdjData))
			{
				if (this.GbItemAjdEn)
				{
					this.numericUpDown1.Value = this.CurrAdjData;
				}
				else if (!this.serialPort1.IsOpen)
				{
					try
					{
						this.serialPort1.Open();
						this.GbItemAjdEn = true;
						string text = this.GetAdjItemDataPro1(this.numericUpDown1.Value.ToString());
						int num = this.TabControlBuf[this.CurrtabControl];
						if (num == 0)
						{
							str = "30";
						}
						else if (num == 1)
						{
							str = "31";
						}
						else if (num == 2)
						{
							str = "32";
						}
						text = "FEFEEEEFFA5556" + str + text + "FD";
						this.CommuItem = 3;
						this.listBox1.Items.Add(string.Concat(new object[]
						{
							"/****进入相应调试选项:  ",
							this.CurrAdjItem,
							"  调试数值:  ",
							this.CurrAdjData,
							"  *************************/"
						}));
						Thread.Sleep(100);
						this.SendComDatPro(text, 13, 7);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0003C9F4 File Offset: 0x0003ABF4
		private void trackBar1_ValueChanged(object sender, EventArgs e)
		{
			string str = "";
			if (this.trackBar1.Value != this.CurrAdjData)
			{
				if (this.GbItemAjdEn)
				{
					this.trackBar1.Value = this.CurrAdjData;
				}
				else if (!this.serialPort1.IsOpen)
				{
					try
					{
						this.serialPort1.Open();
						Thread.Sleep(100);
						this.GbItemAjdEn = true;
						string text = this.GetAdjItemDataPro1(this.trackBar1.Value.ToString());
						int num = this.TabControlBuf[this.CurrtabControl];
						if (num == 0)
						{
							str = "30";
						}
						else if (num == 1)
						{
							str = "31";
						}
						else if (num == 2)
						{
							str = "32";
						}
						text = "FEFEEEEFFA5556" + str + text + "FD";
						this.CommuItem = 3;
						this.listBox1.Items.Add("/**********************进入相应调试选项及调试数值*************************/");
						this.SendComDatPro(text, 13, 7);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0003CB38 File Offset: 0x0003AD38
		private void trackBar1_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				this.button4_Click(sender, e);
			}
			else if (e.KeyChar == '\u001b')
			{
				this.button5_Click(sender, e);
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0003CB80 File Offset: 0x0003AD80
		private void dataGridView1_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				this.EntItemComAllPro(this.dataGridView1, 0);
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0003CBAD File Offset: 0x0003ADAD
		private void button8_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0003CBB8 File Offset: 0x0003ADB8
		private void TestModWin_FormClosed(object sender, FormClosedEventArgs e)
		{
			try
			{
				this.numericUpDown2.Visible = false;
				this.numericUpDown3.Visible = false;
				if (this.GbTestMod)
				{
					byte b = this.OpenWkorkComPro();
					Thread.Sleep(200);
					if (b != 0)
					{
						this.GbTestMod = false;
						this.CommuItem = 1;
						byte[] array = new byte[13];
						for (int i = 0; i < 13; i++)
						{
							string value = "FEFEEEEFF155563838000000FD".Substring(2 * i, 2);
							array[i] = Convert.ToByte(value, 16);
						}
						this.serialPort1.ReceivedBytesThreshold = 50;
						this.serialPort1.Write(array, 0, 13);
						do
						{
							b = (byte)this.serialPort1.BytesToWrite;
						}
						while (b != 0);
						this.serialPort1.Close();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0003CCCC File Offset: 0x0003AECC
		private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.CurrtabControl = this.tabControl1.SelectedIndex;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0003CCE0 File Offset: 0x0003AEE0
		private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (1 == this.comboBox4.SelectedIndex)
			{
				this.OnlyOneLine = false;
			}
			else
			{
				this.OnlyOneLine = true;
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0003CD14 File Offset: 0x0003AF14
		private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			int index = this.dataGridView2.CurrentRow.Index;
			if (index >= this.ConStrTable2ListNum[2] && index < this.ConStrTable2ListNum[3])
			{
				this.EntItemComAllPro(this.dataGridView2, 1);
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0003CD64 File Offset: 0x0003AF64
		private void dataGridView3_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			int index = this.dataGridView3.CurrentRow.Index;
			if (index >= this.ConStrTable3ListNum[2] && index < this.ConStrTable3ListNum[3])
			{
				this.EntItemComAllPro(this.dataGridView3, 2);
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0003CDB4 File Offset: 0x0003AFB4
		private void WriteCurBand(bool CurrentDataEn)
		{
			try
			{
				byte b = this.OpenWkorkComPro();
				Thread.Sleep(200);
				if (b != 0)
				{
					this.CommuCt = 0;
					this.CommuItem = 8;
					this.GbWRCurreDataEn = CurrentDataEn;
					int num = this.TabControlBuf[this.CurrtabControl];
					if (num == 0)
					{
						this.IicAddress = this.ConTetBegAdd;
						this.GiTestWriteDataTm = this.ConTestBand1Tm;
					}
					else if (num == 1)
					{
						this.IicAddress = this.ConTetBegAdd + 32 * this.ConTestBand1Tm;
						this.GiTestWriteDataTm = this.ConTestBand2Tm;
					}
					else if (num == 2)
					{
						this.IicAddress = this.ConTetBegAdd + 32 * this.ConTestBand1Tm + 32 * this.ConTestBand2Tm;
						this.GiTestWriteDataTm = this.ConTestBand3Tm;
					}
					this.GiDefDataBuf = "";
					this.listBox1.Items.Add("/**********************批写当前频段测试模式*************************/");
					this.SendComDatPro("FEFEEEEFF255563838000000FD", 13, 7);
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0003CEF0 File Offset: 0x0003B0F0
		private void button9_Click(object sender, EventArgs e)
		{
			this.numericUpDown2.Visible = false;
			this.numericUpDown3.Visible = false;
			this.GbCommDelay = (int)Convert.ToInt16(this.textBox1.Text, 10);
			this.WriteCurBand(false);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0003CF30 File Offset: 0x0003B130
		private void dataGridView2_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				this.EntItemComAllPro(this.dataGridView2, 1);
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0003CF60 File Offset: 0x0003B160
		private void dataGridView3_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				this.EntItemComAllPro(this.dataGridView3, 2);
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0003CF90 File Offset: 0x0003B190
		private void TextBoxResPro(NumericUpDown numericUpDo, int length, string name)
		{
			try
			{
				int value = (int)Convert.ToInt16(name, 10);
				numericUpDo.Value = value;
				numericUpDo.TextAlign = HorizontalAlignment.Center;
				numericUpDo.Visible = true;
			}
			catch
			{
			}
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0003CFE0 File Offset: 0x0003B1E0
		private string GetCurrCellText(DataGridView dataGridVi)
		{
			string result = "";
			try
			{
				int rowIndex = dataGridVi.SelectedCells[0].RowIndex;
				int columnIndex = dataGridVi.SelectedCells[0].ColumnIndex;
				result = dataGridVi[columnIndex, rowIndex].Value.ToString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0003D050 File Offset: 0x0003B250
		private void FreEditPro(DataGridView dataGridVi, NumericUpDown numericUpDow, char KeyDat, bool TempBit)
		{
			Rectangle cellDisplayRectangle = dataGridVi.GetCellDisplayRectangle(dataGridVi.CurrentCell.ColumnIndex, dataGridVi.CurrentCell.RowIndex, false);
			numericUpDow.Left = cellDisplayRectangle.Left + 3;
			numericUpDow.Top = cellDisplayRectangle.Top + 3;
			numericUpDow.Width = cellDisplayRectangle.Width;
			numericUpDow.Height = cellDisplayRectangle.Height;
			numericUpDow.TextAlign = HorizontalAlignment.Center;
			numericUpDow.Visible = true;
			numericUpDow.Focus();
			string name;
			if (TempBit)
			{
				if (KeyDat >= '0' && KeyDat <= '9')
				{
					name = KeyDat.ToString();
				}
				else
				{
					name = this.GetCurrCellText(dataGridVi);
				}
			}
			else
			{
				name = this.GetCurrCellText(dataGridVi);
			}
			this.TextBoxResPro(numericUpDow, 9, name);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0003D118 File Offset: 0x0003B318
		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (this.dataGridView1.CurrentCell.ColumnIndex == 2)
			{
				this.FreEditPro(this.dataGridView1, this.numericUpDown2, '\r', false);
			}
			else
			{
				this.numericUpDown2.Visible = false;
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0003D168 File Offset: 0x0003B368
		private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (this.dataGridView3.CurrentCell.ColumnIndex == 2)
			{
				this.FreEditPro(this.dataGridView3, this.numericUpDown3, '\r', false);
			}
			else
			{
				this.numericUpDown3.Visible = false;
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0003D1B8 File Offset: 0x0003B3B8
		private void numericUpDown3_Leave(object sender, EventArgs e)
		{
			if (!this.GbAutoAdd)
			{
				int rowIndex = this.dataGridView3.CurrentCell.RowIndex;
				this.dataGridView3.Rows[rowIndex].Cells[this.dataGridView3.CurrentCell.ColumnIndex].Value = this.numericUpDown3.Value.ToString();
			}
			else
			{
				this.numericUpDownX_Leave(this.dataGridView3, this.numericUpDown3, this.ConStrTable03Num);
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0003D244 File Offset: 0x0003B444
		private void numericUpDownX_Leave(DataGridView dataGridViewx, NumericUpDown NumericUpDownX, int[] ConStrTableXNum)
		{
			int i = dataGridViewx.CurrentCell.RowIndex;
			string value = NumericUpDownX.Value.ToString();
			dataGridViewx.Rows[i].Cells[dataGridViewx.CurrentCell.ColumnIndex].Value = NumericUpDownX.Value.ToString();
			int j = 0;
			while (i >= ConStrTableXNum[j])
			{
				j++;
			}
			int num;
			if (j != 0)
			{
				num = j - 1;
			}
			else
			{
				num = 0;
			}
			int num2 = ConStrTableXNum[num];
			if (ConStrTableXNum[j] == ConStrTableXNum[num])
			{
				num2 = 0;
			}
			int num3 = ConStrTableXNum[j] - num2;
			for (j = 0; j < num3; j++)
			{
				dataGridViewx.Rows[num2 + j].Cells[dataGridViewx.CurrentCell.ColumnIndex].Value = value;
			}
			NumericUpDownX.Visible = false;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0003D338 File Offset: 0x0003B538
		private void numericUpDown2_Leave(object sender, EventArgs e)
		{
			if (!this.GbAutoAdd)
			{
				int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
				this.dataGridView1.Rows[rowIndex].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value = this.numericUpDown2.Value.ToString();
			}
			else
			{
				this.numericUpDownX_Leave(this.dataGridView1, this.numericUpDown2, this.ConStrTable01Num);
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0003D3C4 File Offset: 0x0003B5C4
		private void button10_Click(object sender, EventArgs e)
		{
			this.numericUpDown2.Visible = false;
			this.numericUpDown3.Visible = false;
			this.GiCurrDataBuf = this.GetDataFromGridView(2);
			this.GbCommDelay = (int)Convert.ToInt16(this.textBox1.Text, 10);
			this.WriteCurBand(true);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0003D41C File Offset: 0x0003B61C
		private void button11_Click(object sender, EventArgs e)
		{
			this.openFileDialog1.CheckFileExists = true;
			this.openFileDialog1.CheckPathExists = true;
			this.openFileDialog1.Multiselect = true;
			this.openFileDialog1.ReadOnlyChecked = true;
			this.openFileDialog1.ShowHelp = true;
			this.openFileDialog1.Filter = "（*.Test）|*.Test|（*.*）|*.*";
			this.openFileDialog1.FileName = "TestData";
			this.openFileDialog1.ShowDialog();
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0003D49C File Offset: 0x0003B69C
		private void SaveAllDataToTestFile1(string FileNameTemp)
		{
			string text = Class1.ReadFileDataPro(FileNameTemp);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			text = Class1.ReadFileDataPro(this.GiFilePathName);
			string[] array2 = text.Split(new char[]
			{
				'\r'
			});
			int num = array2.GetLength(0) - 1;
			int num2;
			for (num2 = array.GetLength(0) - 1; num2 != 0; num2--)
			{
				text = array[num2];
				if (text.Length != 0 && text != "\n" && text != "n")
				{
					break;
				}
			}
			if (num >= num2)
			{
				for (int i = 0; i < num2; i++)
				{
					array2[i] = array[i];
				}
			}
			string fileName = Class1.MainFilePath + "TestModDef.icf";
			Class1.SaveFileDataPro(fileName, array2);
			this.LoadFileDataDisPro();
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0003D593 File Offset: 0x0003B793
		private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
		{
			this.SaveAllDataToTestFile1(this.openFileDialog1.FileName);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0003D5A8 File Offset: 0x0003B7A8
		private void radioButton2_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radioButton2.Checked)
			{
				this.GbAutoAdd = true;
			}
			else
			{
				this.GbAutoAdd = false;
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0003D5DC File Offset: 0x0003B7DC
		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0003D5E0 File Offset: 0x0003B7E0
		private void label1_DoubleClick(object sender, EventArgs e)
		{
			if (this.label32.Enabled)
			{
				this.label32.Enabled = false;
				this.label32.Visible = false;
				this.textBox1.Enabled = false;
				this.textBox1.Visible = false;
			}
			else
			{
				this.label32.Enabled = true;
				this.label32.Visible = true;
				this.textBox1.Enabled = true;
				this.textBox1.Visible = true;
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0003D670 File Offset: 0x0003B870
		private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (this.dataGridView2.CurrentCell.ColumnIndex == 2)
			{
				this.FreEditPro(this.dataGridView2, this.numericUpDown4, '\r', false);
			}
			else
			{
				this.numericUpDown4.Visible = false;
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0003D6C0 File Offset: 0x0003B8C0
		private void numericUpDown4_Leave(object sender, EventArgs e)
		{
			if (!this.GbAutoAdd)
			{
				int rowIndex = this.dataGridView2.CurrentCell.RowIndex;
				this.dataGridView2.Rows[rowIndex].Cells[this.dataGridView2.CurrentCell.ColumnIndex].Value = this.numericUpDown4.Value.ToString();
			}
			else
			{
				this.numericUpDownX_Leave(this.dataGridView2, this.numericUpDown4, this.ConStrTable02Num);
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0003F1D4 File Offset: 0x0003D3D4
		// Note: this type is marked as 'beforefieldinit'.
		static TestModWin()
		{
			string[,] array = new string[2, 12];
			array[0, 0] = "序号";
			array[0, 1] = "调整选项";
			array[0, 2] = "当前值";
			array[0, 3] = "默认值";
			array[0, 4] = "说明";
			array[0, 5] = "静噪模式";
			array[0, 6] = " 功率";
			array[0, 7] = "遇忙禁发 ";
			array[0, 8] = "步进";
			array[0, 9] = " 带宽";
			array[0, 10] = "可选信令";
			array[0, 11] = "信道名称";
			array[1, 0] = "No. ";
			array[1, 1] = "  Adj Item";
			array[1, 2] = "Cur Data";
			array[1, 3] = "  Default Data";
			array[1, 4] = "  Instruction";
			array[1, 5] = "Sql Tyep";
			array[1, 6] = "Power";
			array[1, 7] = "   B_Lock";
			array[1, 8] = "Step";
			array[1, 9] = "Wide";
			array[1, 10] = " Signal";
			array[1, 11] = " Ch Name";
			TestModWin.DataGridName = array;
			array = new string[2, 17];
			array[0, 0] = "确定";
			array[0, 1] = "取消";
			array[0, 2] = "发射开始";
			array[0, 3] = "发射结束";
			array[0, 4] = "重新检测端口";
			array[0, 5] = "进入测试模式";
			array[0, 6] = "批写所有频段(默认值)";
			array[0, 7] = "批写当前频段(默认值)";
			array[0, 8] = "退出";
			array[0, 9] = "写入当前值";
			array[0, 10] = "打开测试文件";
			array[0, 11] = "退出测试模式";
			array[0, 12] = "保存为默认值";
			array[0, 13] = "串口选择";
			array[0, 14] = "退出";
			array[0, 15] = "退出";
			array[0, 16] = "退出";
			array[1, 0] = "Enter";
			array[1, 1] = "Cancel";
			array[1, 2] = "Ptt Start";
			array[1, 3] = "Ptt Up";
			array[1, 4] = "Com Res";
			array[1, 5] = "Enter Test";
			array[1, 6] = "Write All";
			array[1, 7] = "Write Cur Band";
			array[1, 8] = "Exit";
			array[1, 9] = "Write Cur Data";
			array[1, 10] = "Open TestFile";
			array[1, 11] = "Exit TestMod";
			array[1, 12] = "Save Default";
			array[1, 13] = "Com Select";
			array[1, 14] = "退出";
			array[1, 15] = "退出";
			array[1, 16] = "退出";
			TestModWin.Button_EngCh = array;
		}

		// Token: 0x040001CD RID: 461
		private static System.Timers.Timer aTimer1;

		// Token: 0x040001CE RID: 462
		public static string[,] DataGridName;

		// Token: 0x040001CF RID: 463
		public static string[,] Button_EngCh;

		// Token: 0x040001D0 RID: 464
		private string[,] MessBoxName;

		// Token: 0x040001D1 RID: 465
		private int GbCommDelay;

		// Token: 0x040001D2 RID: 466
		private string[,] ConStrTable11;

		// Token: 0x040001D3 RID: 467
		private string[,] ConStrTable1;

		// Token: 0x040001D4 RID: 468
		private int[] ConStrTable1Num;

		// Token: 0x040001D5 RID: 469
		private string[,] ConStrTable22;

		// Token: 0x040001D6 RID: 470
		private string[,] ConStrTable2;

		// Token: 0x040001D7 RID: 471
		private int[] ConStrTable2Num;

		// Token: 0x040001D8 RID: 472
		private string[,] ConStrTable33;

		// Token: 0x040001D9 RID: 473
		private string[,] ConStrTable3;

		// Token: 0x040001DA RID: 474
		private int[] ConStrTable3Num;

		// Token: 0x040001DB RID: 475
		private int[] ConStrTable1ListNum;

		// Token: 0x040001DC RID: 476
		private int[] ConStrTable2ListNum;

		// Token: 0x040001DD RID: 477
		private int[] ConStrTable3ListNum;

		// Token: 0x040001DE RID: 478
		private int[] ConStrTable01Num;

		// Token: 0x040001DF RID: 479
		private int[] ConStrTable02Num;

		// Token: 0x040001E0 RID: 480
		private int[] ConStrTable03Num;

		// Token: 0x040001E1 RID: 481
		public string BaudRadio;

		// Token: 0x040001E2 RID: 482
		private int ConOneTmReadCt;

		// Token: 0x040001E3 RID: 483
		private int ConOneTmWriteCt;

		// Token: 0x040001E4 RID: 484
		private int ConTetBegAdd;

		// Token: 0x040001E5 RID: 485
		private int ConTestBand1Tm;

		// Token: 0x040001E6 RID: 486
		private int ConTestBand2Tm;

		// Token: 0x040001E7 RID: 487
		private int ConTestBand3Tm;

		// Token: 0x040001E8 RID: 488
		private int ConTestReadDataTm;

		// Token: 0x040001E9 RID: 489
		private int ConTestWriteDataTm;

		// Token: 0x040001EA RID: 490
		public string GiFilePathName;

		// Token: 0x040001EB RID: 491
		private string GiCurrDataBuf;

		// Token: 0x040001EC RID: 492
		private string GiDefDataBuf;

		// Token: 0x040001ED RID: 493
		private string ComTempStr;

		// Token: 0x040001EE RID: 494
		private string[] WriteDataBuf;

		// Token: 0x040001EF RID: 495
		private int CurrtabControl;

		// Token: 0x040001F0 RID: 496
		private int[] TabControlBuf;

		// Token: 0x040001F1 RID: 497
		private bool GbWRCurreDataEn;

		// Token: 0x040001F2 RID: 498
		private bool OnlyOneLine;

		// Token: 0x040001F3 RID: 499
		private bool ComFail;

		// Token: 0x040001F4 RID: 500
		private bool GbTestMod;

		// Token: 0x040001F5 RID: 501
		private int GbResSendTm;

		// Token: 0x040001F6 RID: 502
		private string CurrCommandStr;

		// Token: 0x040001F7 RID: 503
		private byte CurrSendByteCt;

		// Token: 0x040001F8 RID: 504
		private byte CurrAckByteCt;

		// Token: 0x040001F9 RID: 505
		private bool GbAutoAdd;

		// Token: 0x040001FA RID: 506
		private bool GbAtLineMod;

		// Token: 0x040001FB RID: 507
		private bool GbItemAjdEn;

		// Token: 0x040001FC RID: 508
		private string[,] ConStrTable;

		// Token: 0x040001FD RID: 509
		private int[] ConStrTableNum;

		// Token: 0x040001FE RID: 510
		private int IicAddress;

		// Token: 0x040001FF RID: 511
		private int GiTestWriteDataTm;

		// Token: 0x04000200 RID: 512
		public int CurrentCom;

		// Token: 0x04000201 RID: 513
		private int SendByte;

		// Token: 0x04000202 RID: 514
		private int CurrAdjData;

		// Token: 0x04000203 RID: 515
		private int CurrAdjItem;

		// Token: 0x04000204 RID: 516
		private byte[] RxBuffer;

		// Token: 0x04000205 RID: 517
		private byte CommuCt;

		// Token: 0x04000206 RID: 518
		private byte CommuItem;
	}
}
