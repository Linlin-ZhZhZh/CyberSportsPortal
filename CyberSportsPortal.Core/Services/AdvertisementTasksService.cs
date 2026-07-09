using CyberSportsPortal.Data.Model.Views;
using System;
using System.Collections.Generic;

namespace CyberSportsPortal.Core.Services;

public class AdvertisementTasksService
{
    public List<KeyValuePair<int, int>> GetProbabilities(List<AdvertisingCompanyView> companies)
    {
        int currentYearDate = DateTime.Now.Year;
        decimal totalSum = 0;
        var companySums = new List<decimal>();

        foreach (var company in companies)
        {
            decimal companySum = 0;
            foreach (var payment in company.PaymentInfo) 
            { 
                if (payment.PaymentDate.Year == currentYearDate)
                {
                    companySum += payment.PaymentSum;
                }
                companySums.Add(companySum);
                totalSum += companySum;
            }
        }
        var result = new List<KeyValuePair<int, int>>();
        for (int i = 0; i < companies.Count; i++)
        {
            int probability = (int)Math.Floor(companySums[i] / totalSum * 100);
            result.Add(new KeyValuePair<int, int>(companies[i].Id, probability));
        }
        return result;
    }
}