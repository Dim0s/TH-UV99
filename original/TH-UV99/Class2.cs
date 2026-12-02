using System;

namespace _8890DTest
{
	// Token: 0x02000011 RID: 17
	internal class Class2
	{
		// Token: 0x060001B2 RID: 434 RVA: 0x0001F464 File Offset: 0x0001D664
		public static void GetRfRangPro1(int BandNum)
		{
			if (BandNum == 1)
			{
				string datastr = "005A620200400d03005A620200400d03";
				Class2.GetRfRangOnePro(datastr, 2);
			}
			else if (BandNum == 0)
			{
				string datastr = "00C077CCC080090100C077CCC0800901";
				Class2.GetRfRangOnePro(datastr, 2);
			}
			else if (BandNum == 2)
			{
				string datastr = "80969800804A5D0580969800804A5D05";
				Class2.GetRfRangOnePro(datastr, 2);
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0001F4D0 File Offset: 0x0001D6D0
		public static int StringChUsefulPro(string strtemp, int i)
		{
			strtemp = strtemp.Substring(7 + i / 8 * 2, 2);
			int num = Convert.ToInt32(strtemp, 16);
			i %= 8;
			switch (i)
			{
			case 0:
				num &= 1;
				break;
			case 1:
				num &= 2;
				break;
			case 2:
				num &= 4;
				break;
			case 3:
				num &= 8;
				break;
			case 4:
				num &= 16;
				break;
			case 5:
				num &= 32;
				break;
			case 6:
				num &= 64;
				break;
			case 7:
				num &= 128;
				break;
			}
			int result;
			if (num != 0)
			{
				result = 1;
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0001F578 File Offset: 0x0001D778
		public static string GetOneChStringPro(string[] n, int i)
		{
			int num = Class1.ConOneChDatCt * i / Class1.ConOneRowDatCt;
			num += Class1.ChInfAddr / Class1.ConOneRowDatCt;
			string text = n[Class1.FielBegRow + num];
			text = Class2.AutoAdd_n_Pro(text);
			string text2 = text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			text = n[Class1.FielBegRow + num + 1];
			text = Class2.AutoAdd_n_Pro(text);
			text2 += text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			num = Class1.ConOneChDatCt * i % Class1.ConOneRowDatCt;
			num <<= 1;
			return text2.Substring(num, 2 * Class1.ConOneChDatCt);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0001F62C File Offset: 0x0001D82C
		public static string GetOneChStringAddNamePro(string[] n, int i)
		{
			int num = Class1.ConOneChNameDatCt * i / Class1.ConOneRowDatCt;
			num += Class1.ChInfNameAddr / Class1.ConOneRowDatCt;
			string text = n[Class1.FielBegRow + num];
			text = Class2.AutoAdd_n_Pro(text);
			string text2 = text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			text = n[Class1.FielBegRow + num + 1];
			text = Class2.AutoAdd_n_Pro(text);
			text2 += text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			num = Class1.ConOneChNameDatCt * i % Class1.ConOneRowDatCt;
			num <<= 1;
			return text2.Substring(num, 2 * Class1.ConOneChNameDatCt);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0001F6E0 File Offset: 0x0001D8E0
		public static string StringChgPro(string StrTemp1, int data)
		{
			string text = "";
			for (int i = 0; i < data; i++)
			{
				string str = StrTemp1.Substring(2 * i, 2);
				text = str + text;
			}
			return text;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0001F720 File Offset: 0x0001D920
		public static string StringChgFrePro(string StrTemp, int data)
		{
			StrTemp = Convert.ToInt32(StrTemp, 16).ToString();
			StrTemp = StrTemp.Insert(StrTemp.Length - data, ".");
			return StrTemp;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0001F75C File Offset: 0x0001D95C
		public static string StringGetDcsPro(string StrTemp)
		{
			int num = Convert.ToInt32(StrTemp, 16);
			num &= 511;
			StrTemp = Convert.ToString(num, 8);
			num = StrTemp.Length;
			if (num < 3)
			{
				for (int i = 0; i < 3 - num; i++)
				{
					StrTemp = "0" + StrTemp;
				}
			}
			return StrTemp;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0001F7BC File Offset: 0x0001D9BC
		private static string ChgToSubDataPro(string StrTemp, int Temp)
		{
			if (0 == Temp)
			{
				StrTemp = Class1.CtcTone[0];
			}
			else if (1 == Temp)
			{
				StrTemp = Class2.StringChgFrePro(StrTemp, 1);
			}
			else if (2 == Temp)
			{
				StrTemp = Class2.StringGetDcsPro(StrTemp);
				StrTemp += "N";
			}
			else if (3 == Temp)
			{
				StrTemp = Class2.StringGetDcsPro(StrTemp);
				StrTemp += "I";
			}
			return StrTemp;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0001F844 File Offset: 0x0001DA44
		public static string Rx_TxChgToSubDataPro(string StrTemp, int DcsI)
		{
			StrTemp = StrTemp.Substring(1, 3);
			int num = Convert.ToInt32(StrTemp, 16);
			num &= 4095;
			if (num <= 2600)
			{
				if (num <= 511)
				{
					if (1 == DcsI)
					{
						StrTemp = Class2.ChgToSubDataPro(StrTemp, 3);
					}
					else
					{
						StrTemp = Class2.ChgToSubDataPro(StrTemp, 2);
					}
				}
				else
				{
					StrTemp = Class2.ChgToSubDataPro(StrTemp, 1);
				}
			}
			else
			{
				StrTemp = Class2.ChgToSubDataPro(StrTemp, 0);
			}
			return StrTemp;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0001F8C8 File Offset: 0x0001DAC8
		public static string StringChNamePro(string StrTemp1)
		{
			string text = "";
			for (int i = 0; i < StrTemp1.Length / 2; i++)
			{
				string text2 = StrTemp1.Substring(2 * i, 2);
				int asciiCode = Convert.ToInt32(text2, 16);
				text2 = Class1.AsciiToStr(asciiCode);
				text += text2;
			}
			return text;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0001F924 File Offset: 0x0001DB24
		public static string DoubleDataChgPro(string StrTemp)
		{
			try
			{
				string text = Convert.ToDouble(StrTemp).ToString();
				int num = StrTemp.IndexOf(".");
				int num2 = StrTemp.IndexOf(",");
				int num3 = text.IndexOf(".");
				int num4 = text.IndexOf(",");
				int length = text.Length;
				if (num > 0)
				{
					if (num3 < 0)
					{
						if (length != num)
						{
							StrTemp = StrTemp.Replace(".", ",");
						}
					}
				}
				else if (num2 > 0)
				{
					if (num4 < 0)
					{
						if (length != num2)
						{
							StrTemp = StrTemp.Replace(",", ".");
						}
					}
				}
			}
			catch
			{
				int num5 = StrTemp.IndexOf(".");
				if (num5 > -1)
				{
					StrTemp = StrTemp.Replace(".", ",");
				}
				else
				{
					StrTemp = StrTemp.Replace(",", ".");
				}
			}
			return StrTemp;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0001FA74 File Offset: 0x0001DC74
		public static string StrDataPro(string StrTemp)
		{
			StrTemp = Class2.DoubleDataChgPro(StrTemp);
			StrTemp = Convert.ToDouble(StrTemp).ToString();
			return StrTemp;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0001FAA0 File Offset: 0x0001DCA0
		public static string AutoAddFreBytePro(string StrTemp)
		{
			StrTemp = Class2.StrDataPro(StrTemp);
			int num = StrTemp.IndexOf('.');
			if (num == -1)
			{
				num = StrTemp.IndexOf(',');
				if (num == -1)
				{
					StrTemp += ".00000";
					return StrTemp;
				}
			}
			num++;
			if (StrTemp.Length > num)
			{
				string text = StrTemp.Substring(num + 1, StrTemp.Length - num - 1);
				if (text.Length < 5)
				{
					int num2 = 5 - text.Length;
					for (int i = 1; i < num2; i++)
					{
						StrTemp += "0";
					}
				}
			}
			else
			{
				StrTemp += "00000";
			}
			return StrTemp;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0001FB78 File Offset: 0x0001DD78
		public static string DataUseFulFreChk(string StrTemp, int TxFreData)
		{
			try
			{
				if (StrTemp == "")
				{
					return StrTemp;
				}
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				double num = Convert.ToDouble(StrTemp);
				num *= 100000.0;
				if (num < (double)Class1.FreBandData[0, TxFreData] || num > (double)Class1.FreBandData[0, TxFreData + 1] || 0 == Class1.FreBandData[0, TxFreData])
				{
					if (num < (double)Class1.FreBandData[1, TxFreData] || num > (double)Class1.FreBandData[1, TxFreData + 1] || 0 == Class1.FreBandData[1, TxFreData])
					{
						if (num < (double)Class1.FreBandData[2, TxFreData] || num > (double)Class1.FreBandData[2, TxFreData + 1] || 0 == Class1.FreBandData[2, TxFreData])
						{
							StrTemp = "BandOver";
							return StrTemp;
						}
					}
				}
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				num = Convert.ToDouble(StrTemp);
				num *= 1000.0;
				if (num % 2.5 != 0.0 && num % 6.25 != 0.0)
				{
					int num2 = (int)(num / 2.5);
					int num3 = (int)(num / 6.25);
					num2 *= 250;
					num3 *= 625;
					if (num3 > num2)
					{
						num = (double)num3 / 100000.0;
					}
					else
					{
						num = (double)num2 / 100000.0;
					}
					StrTemp = num.ToString();
				}
				StrTemp = Class2.AutoAddFreBytePro(StrTemp);
			}
			catch
			{
				StrTemp = "";
			}
			return StrTemp;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0001FD74 File Offset: 0x0001DF74
		public static string DataUseFulFreChk1(string StrTemp, int TxFreData, int band)
		{
			try
			{
				if (StrTemp == "")
				{
					return StrTemp;
				}
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				double num = Convert.ToDouble(StrTemp);
				num *= 100000.0;
				if (num < (double)Class1.FreBandData[band, TxFreData] || num > (double)Class1.FreBandData[band, TxFreData + 1] || 0 == Class1.FreBandData[band, TxFreData])
				{
					StrTemp = "BandOver";
					return StrTemp;
				}
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				num = Convert.ToDouble(StrTemp);
				num *= 1000.0;
				if (num % 2.5 != 0.0 && num % 6.25 != 0.0)
				{
					int num2 = (int)(num / 2.5);
					int num3 = (int)(num / 6.25);
					num2 *= 250;
					num3 *= 625;
					if (num3 > num2)
					{
						num = (double)num3 / 100000.0;
					}
					else
					{
						num = (double)num2 / 100000.0;
					}
					StrTemp = num.ToString();
				}
				StrTemp = Class2.AutoAddFreBytePro(StrTemp);
			}
			catch
			{
				StrTemp = "";
			}
			return StrTemp;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0001FEF0 File Offset: 0x0001E0F0
		public static int DataUseFulFreChk02(string StrTemp)
		{
			int result;
			try
			{
				if (StrTemp == "")
				{
					result = 0;
				}
				else
				{
					StrTemp = Class2.DoubleDataChgPro(StrTemp);
					double num = Convert.ToDouble(StrTemp);
					int i;
					for (i = 0; i <= 2; i++)
					{
						if (num >= (double)Class1.FreBand[0, i] && num <= (double)Class1.FreBand[1, i])
						{
							break;
						}
					}
					if (i >= 3)
					{
						result = 0;
					}
					else
					{
						result = i;
					}
				}
			}
			catch
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0001FF8C File Offset: 0x0001E18C
		public static string DataUseFulFreChk01(string StrTemp, int TxFreData)
		{
			try
			{
				if (StrTemp == "")
				{
					return StrTemp;
				}
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				double num = Convert.ToDouble(StrTemp);
				num *= 100000.0;
				if (num < (double)Class1.FreBandData[0, TxFreData] || num > (double)Class1.FreBandData[0, TxFreData + 1] || 0 == Class1.FreBandData[0, TxFreData])
				{
					if (num < (double)Class1.FreBandData[1, TxFreData] || num > (double)Class1.FreBandData[1, TxFreData + 1] || 0 == Class1.FreBandData[1, TxFreData])
					{
						if (num < (double)Class1.FreBandData[2, TxFreData] || num > (double)Class1.FreBandData[2, TxFreData + 1] || 0 == Class1.FreBandData[2, TxFreData])
						{
							StrTemp = "BandOver";
							return StrTemp;
						}
					}
				}
				StrTemp = Class2.AutoAddFreBytePro(StrTemp);
			}
			catch
			{
				StrTemp = "";
			}
			return StrTemp;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x000200D0 File Offset: 0x0001E2D0
		public static string AutoRetFreBytePro(string StrTemp, int TxFreData)
		{
			string a = Class2.DataUseFulFreChk01(StrTemp, TxFreData);
			if (a == "BandOver")
			{
				int num = Class2.DataUseFulFreChk02(StrTemp);
				int num2 = Class1.FreBandData[num, 0];
				StrTemp = Class2.AutoAddFreBytePro((num2 / 100000).ToString());
			}
			return StrTemp;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0002012C File Offset: 0x0001E32C
		public static string DataUseFulFreChk5(string StrTemp, int TxFreData, int FreBand)
		{
			try
			{
				if (StrTemp == "")
				{
					return StrTemp;
				}
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				double num = Convert.ToDouble(StrTemp);
				num *= 100000.0;
				if (num < (double)Class1.FreBandData[FreBand, TxFreData] || num > (double)Class1.FreBandData[FreBand, TxFreData + 1] || 0 == Class1.FreBandData[FreBand, TxFreData])
				{
					StrTemp = "BandOver";
					return StrTemp;
				}
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				num = Convert.ToDouble(StrTemp);
				num *= 1000.0;
				if (num % 2.5 != 0.0 && num % 6.25 != 0.0)
				{
					int num2 = (int)(num / 2.5);
					int num3 = (int)(num / 6.25);
					num2 *= 250;
					num3 *= 625;
					if (num3 > num2)
					{
						num = (double)num3 / 100000.0;
					}
					else
					{
						num = (double)num2 / 100000.0;
					}
					StrTemp = num.ToString();
				}
				StrTemp = Class2.AutoAddFreBytePro(StrTemp);
			}
			catch
			{
				StrTemp = "";
			}
			return StrTemp;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000202A8 File Offset: 0x0001E4A8
		public static string DataUseFulFreShiftChk(string StrTemp, int Band)
		{
			try
			{
				if (StrTemp == "")
				{
					return StrTemp;
				}
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				double num = Convert.ToDouble(StrTemp);
				num *= 100000.0;
				if ((num > 12000000.0 && Band == 1) || (num > 12000000.0 && Band == 3))
				{
					StrTemp = "BandOver";
					return StrTemp;
				}
				if ((num > 4000000.0 && Band == 0) || (num > 4000000.0 && Band == 2))
				{
					StrTemp = "BandOver";
					return StrTemp;
				}
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				num = Convert.ToDouble(StrTemp);
				num *= 1000.0;
				if (num % 2.5 != 0.0 && num % 6.25 != 0.0)
				{
					int num2 = (int)(num / 2.5);
					int num3 = (int)(num / 6.25);
					num2 *= 250;
					num3 *= 625;
					if (num3 > num2)
					{
						num = (double)num3 / 100000.0;
					}
					else
					{
						num = (double)num2 / 100000.0;
					}
					StrTemp = num.ToString();
				}
				StrTemp = Class2.AutoAddFreBytePro(StrTemp);
			}
			catch
			{
				StrTemp = "";
			}
			return StrTemp;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00020454 File Offset: 0x0001E654
		public static string ChgRxFreToDataPro(string StrTemp)
		{
			string result;
			if (StrTemp == "")
			{
				StrTemp = "FFFFFFFF";
				result = StrTemp;
			}
			else
			{
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				double num = Convert.ToDouble(StrTemp);
				num *= 100000.0;
				int num2 = (int)num;
				num %= 1.0;
				if (num >= 0.5)
				{
					num2++;
				}
				StrTemp = num2.ToString();
				StrTemp = Class1.ConvertString(StrTemp, 10, 16);
				if (StrTemp.Length < 8)
				{
					num2 = 8 - StrTemp.Length;
					for (int i = 0; i < num2; i++)
					{
						StrTemp = "0" + StrTemp;
					}
				}
				StrTemp = Class2.StringChgPro(StrTemp, 4);
				result = StrTemp;
			}
			return result;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00020524 File Offset: 0x0001E724
		private static string AutoAdd2ToneBytePro(string StrTemp)
		{
			StrTemp = Class2.StrDataPro(StrTemp);
			int num = StrTemp.IndexOf('.');
			if (num == -1)
			{
				num = StrTemp.IndexOf(',');
				if (num == -1)
				{
					StrTemp += ".0";
					return StrTemp;
				}
			}
			num++;
			if (StrTemp.Length <= num)
			{
				StrTemp += "0";
			}
			return StrTemp;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0002059C File Offset: 0x0001E79C
		public static string DataUseFulToneChk(string StrTemp)
		{
			try
			{
				if (StrTemp == "")
				{
					return StrTemp;
				}
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				double num = Convert.ToDouble(StrTemp);
				if (num < (double)Class1.Tone2Band[0] || num > (double)Class1.Tone2Band[1])
				{
					StrTemp = "BandOver";
					return StrTemp;
				}
				StrTemp = num.ToString();
				StrTemp = Class2.AutoAdd2ToneBytePro(StrTemp);
			}
			catch
			{
				StrTemp = "";
			}
			return StrTemp;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00020634 File Offset: 0x0001E834
		public static string ChgToneToDataPro(string StrTemp)
		{
			string result;
			if (StrTemp == "")
			{
				StrTemp = "2020";
				result = StrTemp;
			}
			else
			{
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				double num = Convert.ToDouble(StrTemp);
				num *= 10.0;
				StrTemp = ((int)num).ToString();
				StrTemp = Class1.ConvertString(StrTemp, 10, 16);
				if (StrTemp.Length < 4)
				{
					int num2 = 4 - StrTemp.Length;
					for (int i = 0; i < num2; i++)
					{
						StrTemp = "0" + StrTemp;
					}
				}
				result = StrTemp;
			}
			return result;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x000206D8 File Offset: 0x0001E8D8
		public static string ChgCtcToDataPro(string StrTemp)
		{
			StrTemp = Class2.DoubleDataChgPro(StrTemp);
			double num = Convert.ToDouble(StrTemp);
			num *= 10.0;
			StrTemp = ((int)num).ToString();
			StrTemp = Class1.ConvertString(StrTemp, 10, 16);
			if (StrTemp.Length < 4)
			{
				int num2 = 4 - StrTemp.Length;
				for (int i = 0; i < num2; i++)
				{
					StrTemp = "0" + StrTemp;
				}
			}
			StrTemp = Class2.StringChgPro(StrTemp, 2);
			return StrTemp;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00020764 File Offset: 0x0001E964
		public static string ChgDcsToDataPro(string StrTemp)
		{
			StrTemp = Convert.ToInt32(StrTemp).ToString();
			StrTemp = Class1.ConvertString(StrTemp, 8, 16);
			if (StrTemp.Length < 4)
			{
				int num = 4 - StrTemp.Length;
				for (int i = 0; i < num; i++)
				{
					StrTemp = "0" + StrTemp;
				}
			}
			StrTemp = Class2.StringChgPro(StrTemp, 2);
			return StrTemp;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000207D4 File Offset: 0x0001E9D4
		private static string GetDcsToDataPro(string StrTemp)
		{
			StrTemp = StrTemp.Substring(0, StrTemp.Length - 1);
			StrTemp = Convert.ToInt32(StrTemp).ToString();
			StrTemp = Class1.ConvertString(StrTemp, 8, 16);
			StrTemp = Class1.StrAutoAdd0Pro(StrTemp, 3);
			return StrTemp;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0002081C File Offset: 0x0001EA1C
		private static string GetCtcToDataPro(string StrTemp)
		{
			StrTemp = Class2.DoubleDataChgPro(StrTemp);
			double num = Convert.ToDouble(StrTemp);
			num *= 10.0;
			StrTemp = ((int)num).ToString();
			StrTemp = Class1.ConvertString(StrTemp, 10, 16);
			StrTemp = "0" + StrTemp;
			return StrTemp;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00020870 File Offset: 0x0001EA70
		public static string ChgSubToDataPro(string StrTemp)
		{
			if (StrTemp.Length == 4)
			{
				string a = StrTemp.Substring(StrTemp.Length - 1, 1);
				if (a == "N" || a == "n" || a == "I" || a == "i")
				{
					StrTemp = Class2.GetDcsToDataPro(StrTemp);
					StrTemp = "0" + StrTemp;
				}
				else
				{
					StrTemp = Class2.GetCtcToDataPro(StrTemp);
				}
			}
			else if (StrTemp == Class1.CtcTone[0])
			{
				StrTemp = "0FFF";
			}
			else
			{
				StrTemp = Class2.GetCtcToDataPro(StrTemp);
			}
			StrTemp = Class2.StringChgPro(StrTemp, 2);
			return StrTemp;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00020938 File Offset: 0x0001EB38
		public static string ChgStringToAcsPro(string StrTemp, int length)
		{
			string result;
			try
			{
				if (StrTemp.Length < length)
				{
					int num = length - StrTemp.Length;
					for (int i = 0; i < num; i++)
					{
						StrTemp += " ";
					}
				}
				StrTemp = Class1.StrToAscii(StrTemp);
				StrTemp = StrTemp.Substring(0, length << 1);
				result = StrTemp;
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000209B4 File Offset: 0x0001EBB4
		public static int GetShiftDirPro(string StrTemp, string StrTemp1)
		{
			int result = 0;
			if (StrTemp != "FFFFFFFF" && StrTemp != "FFFFFFFF")
			{
				int num = Convert.ToInt32(StrTemp, 16);
				int num2 = Convert.ToInt32(StrTemp1, 16);
				if (num > num2)
				{
					result = 1;
				}
				else if (num > num2)
				{
					result = 2;
				}
			}
			return result;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00020A24 File Offset: 0x0001EC24
		public static string SetSttEn_DisablePro(string strtemp, int i, bool ChEnable)
		{
			string a = strtemp.Substring(0, 1);
			int num;
			if (a == "\n" || a == "n")
			{
				num = 7;
			}
			else
			{
				num = 6;
			}
			string value = strtemp.Substring(num + i / 8 * 2, 2);
			int num2 = Convert.ToInt32(value, 16);
			int num3 = i % 8;
			if (ChEnable)
			{
				switch (num3)
				{
				case 0:
					num2 |= 1;
					break;
				case 1:
					num2 |= 2;
					break;
				case 2:
					num2 |= 4;
					break;
				case 3:
					num2 |= 8;
					break;
				case 4:
					num2 |= 16;
					break;
				case 5:
					num2 |= 32;
					break;
				case 6:
					num2 |= 64;
					break;
				case 7:
					num2 |= 128;
					break;
				}
			}
			else
			{
				switch (num3)
				{
				case 0:
					num2 &= 254;
					break;
				case 1:
					num2 &= 253;
					break;
				case 2:
					num2 &= 251;
					break;
				case 3:
					num2 &= 247;
					break;
				case 4:
					num2 &= 239;
					break;
				case 5:
					num2 &= 223;
					break;
				case 6:
					num2 &= 191;
					break;
				case 7:
					num2 &= 127;
					break;
				}
			}
			string str = strtemp.Substring(0, num + i / 8 * 2);
			string text = Convert.ToString(num2, 16);
			if (text.Length <= 1)
			{
				text = "0" + text;
			}
			string str2 = strtemp.Substring(num + i / 8 * 2 + 2, strtemp.Length - (num + i / 8 * 2 + 2));
			strtemp = str + text + str2;
			return strtemp;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00020BF0 File Offset: 0x0001EDF0
		public static int ChgBoolToDatPro(bool TempBit)
		{
			int result;
			if (!TempBit)
			{
				result = 0;
			}
			else
			{
				result = 1;
			}
			return result;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00020C10 File Offset: 0x0001EE10
		public static string ChgToDatPro(string StrTemp, int ByteNum, int ByteBit)
		{
			int length = StrTemp.Length;
			if (length < ByteNum)
			{
				StrTemp = StrTemp.Substring(0, length);
				for (int i = length + 1; i <= ByteNum; i++)
				{
					int value = i % 16;
					StrTemp += Convert.ToString(value, 16);
				}
			}
			else
			{
				StrTemp = StrTemp.Substring(0, length);
			}
			if (0 == ByteNum % 2)
			{
				string text = Convert.ToString(length, 16);
				if (text.Length <= 1)
				{
					text = "0" + text;
				}
				StrTemp = StrTemp.Substring(0, ByteNum) + text;
			}
			else
			{
				string text = StrTemp.Substring(ByteNum - 1, 1);
				int num = Convert.ToInt32(text, 16);
				num <<= ByteBit;
				num |= length;
				StrTemp = StrTemp.Substring(0, ByteNum - 1) + Convert.ToString(num, 16);
			}
			return StrTemp;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00020D08 File Offset: 0x0001EF08
		public static bool UseFulChkPro(string DtmfChData, int Chnum)
		{
			int num = Convert.ToInt32(DtmfChData, 16);
			switch (Chnum)
			{
			case 0:
				num &= 1;
				break;
			case 1:
				num &= 2;
				break;
			case 2:
				num &= 4;
				break;
			case 3:
				num &= 8;
				break;
			case 4:
				num &= 16;
				break;
			case 5:
				num &= 32;
				break;
			case 6:
				num &= 64;
				break;
			case 7:
				num &= 128;
				break;
			}
			return num != 0;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00020D9C File Offset: 0x0001EF9C
		public static int LookCharDataPro(string[] ArrTemp, string StringTemp)
		{
			int i;
			for (i = 0; i < ArrTemp.Length; i++)
			{
				if (ArrTemp[i] == StringTemp)
				{
					break;
				}
			}
			if (i >= ArrTemp.Length)
			{
				i = 0;
			}
			return i;
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00020DE4 File Offset: 0x0001EFE4
		public static string AutoAdd0Pro(string StrTemp, int TalCt)
		{
			if (StrTemp.Length < TalCt)
			{
				int num = TalCt - StrTemp.Length;
				for (int i = 0; i < num; i++)
				{
					StrTemp = "0" + StrTemp;
				}
			}
			return StrTemp;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00020E30 File Offset: 0x0001F030
		public static string GetChUseFulStringPro(int TotalCt, string StrData)
		{
			int[] array = new int[TotalCt / 8];
			string text;
			for (int i = 0; i < TotalCt; i++)
			{
				array[i / 8] >>= 1;
				text = StrData.Substring(i, 1);
				if (text == "1")
				{
					array[i / 8] = (array[i / 8] | 128);
				}
			}
			text = "";
			if (TotalCt % 8 != 0)
			{
				TotalCt = TotalCt / 8 + 1;
			}
			else
			{
				TotalCt /= 8;
			}
			for (int i = 0; i < TotalCt; i++)
			{
				text += Class2.AutoAdd0Pro(Convert.ToString(array[i], 16), 2);
			}
			return text;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00020EF0 File Offset: 0x0001F0F0
		private static void GetRfRangOnePro(string Datastr, int i)
		{
			string text = Datastr.Substring(0, 8);
			text = Class2.StringChgPro(text, 4);
			string text2 = Datastr.Substring(8, 8);
			text2 = Class2.StringChgPro(text2, 4);
			string text3 = Datastr.Substring(16, 8);
			text3 = Class2.StringChgPro(text3, 4);
			string text4 = Datastr.Substring(24, 8);
			text4 = Class2.StringChgPro(text4, 4);
			try
			{
				int num = Convert.ToInt32(text, 16);
				num = Convert.ToInt32(text2, 16);
				num = Convert.ToInt32(text3, 16);
				num = Convert.ToInt32(text4, 16);
				if (text == "FFFFFFFF" || text2 == "FFFFFFFF")
				{
					Class1.FreBandData[i, 0] = 0;
					Class1.FreBandData[i, 1] = 0;
					Class1.FreBandData[i, 2] = 0;
					Class1.FreBandData[i, 3] = 0;
				}
				else
				{
					num = Convert.ToInt32(text, 16);
					Class1.FreBandData[i, 0] = num;
					num = Convert.ToInt32(text2, 16);
					Class1.FreBandData[i, 1] = num;
					if (text == "FFFFFFFF" || text2 == "FFFFFFFF")
					{
						Class1.FreBandData[i, 2] = 0;
						Class1.FreBandData[i, 3] = 0;
					}
					else
					{
						num = Convert.ToInt32(text3, 16);
						Class1.FreBandData[i, 2] = num;
						num = Convert.ToInt32(text4, 16);
						Class1.FreBandData[i, 3] = num;
					}
				}
			}
			catch
			{
				Class1.FreBandData[i, 0] = 0;
				Class1.FreBandData[i, 1] = 0;
				Class1.FreBandData[i, 2] = 0;
				Class1.FreBandData[i, 3] = 0;
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000210CC File Offset: 0x0001F2CC
		public static void GetRfRangPro(string FileName)
		{
			string text = Class1.ReadFileDataPro(FileName);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.FreBandBegAddr / Class1.ConOneRowDatCt;
			num = Class1.FielBegRow + num;
			string text2 = array[num];
			text2 = Class2.AutoAdd_n_Pro(text2);
			text2 = text2.Substring(Class1.ConUseChDatSta + 1, text2.Length - Class1.ConUseChDatSta - 1);
			string text3 = array[num + 1];
			text3 = Class2.AutoAdd_n_Pro(text3);
			text3 = text3.Substring(Class1.ConUseChDatSta + 1, text3.Length - Class1.ConUseChDatSta - 1);
			text2 += text3;
			if (text2.Length >= 96)
			{
				text2 = text2.Substring(0, 96);
			}
			text3 = text2.Substring(0, 32);
			Class2.GetRfRangOnePro(text3, 0);
			text3 = text2.Substring(32, 32);
			Class2.GetRfRangOnePro(text3, 1);
			text3 = text2.Substring(64, 32);
			Class2.GetRfRangOnePro(text3, 2);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000211BC File Offset: 0x0001F3BC
		public static string AutoAdd_n_Pro(string m)
		{
			string a = m.Substring(0, 1);
			if (a != "\n" && a != "n")
			{
				m = "\n" + m;
			}
			return m;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00021208 File Offset: 0x0001F408
		public static string WannengCode()
		{
			DateTime now = DateTime.Now;
			string text = string.Format("{0:yyyyMMddHH}", now);
			int num = Convert.ToInt32(text.Substring(2, 4), 16);
			int num2 = Convert.ToInt32(text.Substring(4, 2), 16);
			int num3 = Convert.ToInt32(text.Substring(6, 2), 16);
			int num4 = Convert.ToInt32(text.Substring(8, 2), 16);
			num = (num4 ^ num2 ^ 53);
			num2 = (num3 ^ num ^ 53);
			num3 = (num2 ^ num ^ 53);
			num4 = (num3 ^ num2 ^ 53);
			string str = Class1.DataToHexStr((long)num);
			string str2 = Class1.DataToHexStr((long)num2);
			string str3 = Class1.DataToHexStr((long)num3);
			string str4 = Class1.DataToHexStr((long)num4);
			return str + str2 + str3 + str4;
		}
	}
}
