using MySiteWebApi.Models.ResumeModels.ResponseModels;
using MySiteWebApi.Models.ResumeModels.Entities;
using System.Collections.Generic;
using System.Linq;

namespace MySiteWebApi.Models.Converters.ResumeModels
{
    public static class ExpirienceDescriptionLineHelper
    {
        public static ExpirienceDescriptionLineResponse ToExpirienceDescriptionLineResponse(
            this ExpirienceDescriptionLine expirienceDescriptionLine)
        {
            return new ExpirienceDescriptionLineResponse
            {
                Id = expirienceDescriptionLine.Id,
                Line = expirienceDescriptionLine.Line,
                Priority = expirienceDescriptionLine.Priority,
                ExpirienceId = expirienceDescriptionLine.ExpirienceId
            };
        }

        public static IEnumerable<ExpirienceDescriptionLineResponse> ToExpirienceDescriptionLineResponseList(
            this IEnumerable<ExpirienceDescriptionLine> expirienceDescriptionLine)
        {
            return expirienceDescriptionLine?.Select(ToExpirienceDescriptionLineResponse)
                ?? new List<ExpirienceDescriptionLineResponse>();
        }
    }
}