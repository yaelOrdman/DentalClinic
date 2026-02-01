using DentalClinic.Core.Repositories;
using DentalClinic.Core.Services;
using DentalClinic.Data.Repositories;
using DentlClinic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalClinic.Service
{
    public class TreatmentService : ITreatmentService
    {
        private readonly TreatmentRepository _treatmentRepository;
        public TreatmentService(TreatmentRepository treatmentRepository)
        {
            _treatmentRepository = treatmentRepository;
        }
        public Treatment Add(Treatment treatment)
        {
            return _treatmentRepository.Add(treatment);
        }

        public Task DeleteAsync(int id)
        {
            await _treatmentRepository.DeleteAsync(id);
        }

        public Task<Treatment> GetTreatmentByIdAsync(int id)
        {
            return await _treatmentRepository.GetTreatmentByIdAsync(id);
        }

        public Task<List<Treatment>> GetTreatmentsAsync()
        {

            return await _treatmentRepository.GetTreatmentsAsync();
        }

        public Task<Treatment> UpdateAsync(int id, Treatment treatment)
        {
            return await _treatmentRepository.UpdateAsync(id, treatment);
        }


    }
}
