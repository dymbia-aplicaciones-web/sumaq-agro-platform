namespace SumaqAgro.Platform.Certification.Domain.Model;

public enum CertificationError { HarvestBatchNotFound, QualityCertificateNotFound, InvalidData, MemberNotInCooperative, PlotNotOwnedByMember, BatchRuleViolation, CertificateRuleViolation, DuplicateBatch, DuplicateCertificate, ConcurrentChange, CertificateRevoked }
