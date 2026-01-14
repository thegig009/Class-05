using System;
using System.Collections.Generic;
using System.Text;

public class DiscountResult
{
	public double Purchase { get; set; }
	public string Level { get; set; }
	public double DiscountRate { get; set; }
	public double DiscountAmount { get; set; }
	public double NetPrice { get; set; }
	public string Suggestion { get; set; }
}

public class DiscountService
{
	public DiscountResult Calculate(double purchase, bool isMember)
	{
		DiscountResult result = new DiscountResult();
		result.Purchase = purchase;

		double discountRate = 0;
		string level = "ไม่ได้รับส่วนลด";
		double nextLevelAmount = 0;
		int nextLevelRate = 0;

		if (purchase >= 5000)
		{
			discountRate = 0.20;
			level = "Platinum";
		}
		else if (purchase >= 3000)
		{
			discountRate = 0.15;
			level = "Gold";
			nextLevelAmount = 5000;
			nextLevelRate = 20;
		}
		else if (purchase >= 1000)
		{
			discountRate = 0.10;
			level = "Silver";
			nextLevelAmount = 3000;
			nextLevelRate = 15;
		}
		else if (purchase >= 500)
		{
			discountRate = 0.05;
			level = "Bronze";
			nextLevelAmount = 1000;
			nextLevelRate = 10;
		}
		else
		{
			nextLevelAmount = 500;
			nextLevelRate = 5;
		}

		// ส่วนลดสมาชิก
		if (isMember && purchase >= 500)
		{
			discountRate += 0.05;
		}

		result.Level = level;
		result.DiscountRate = discountRate;
		result.DiscountAmount = purchase * discountRate;
		result.NetPrice = purchase - result.DiscountAmount;

		if (nextLevelAmount > 0 && purchase < nextLevelAmount)
		{
			double needMore = nextLevelAmount - purchase;
			result.Suggestion =
				$"ซื้อเพิ่มอีก {needMore:N2} บาท รับส่วนลด {nextLevelRate}%";
		}
		else
		{
			result.Suggestion = "";
		}

		return result;
	}
}
