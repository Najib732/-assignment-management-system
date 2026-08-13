export interface Id {
  id: number;
}

export interface UserType extends Id {
  typeName: string;
}

export interface User extends Id {
  name: string;
  email: string;
  password?: string;
  userTypeId: number;
  userTypeName?: string;
}

export interface AcademicYear extends Id {
  year: string | number;
}

export interface SchoolClass extends Id {
  name: string;
}

export interface Section extends Id {
  name: string;
}

export interface CourseType extends Id {
  typeName: string;
}

export interface Course extends Id {
  name: string;
  courseTypeId?: number;
}

export interface Subject extends Id {
  name: string;
}

export interface SectionRecord extends Id {
  sectionId: number;
  classId: number;
  academicYearId: number;
}

export interface SubjectRecord extends Id {
  subjectId: number;
  classId?: number;
  academicYearId?: number;
}

export interface StudentAcademicProfile extends Id {
  userId: number;
  academicYearId: number;
  classId?: number;
  sectionId?: number;
}

export interface TeacherAcademicProfile extends Id {
  userId: number;
  academicYearId: number;
}

export interface AssignmentStatus extends Id {
  name: string;
}

export const STATUS_KIND: Record<string, "pending" | "confirmed" | "late" | "graded" | "default"> = {
  pending: "pending",
  confirmed: "confirmed",
  late: "late",
  graded: "graded",
};

export interface Assignment extends Id {
  teacherId: number;
  classId: number;
  sectionId: number;
  yearId: number;
  title: string;
  description?: string;
  filePath?: string;
  mark: number;
  deadline: string;
  createdAt?: string;
}

export interface SubmissionAssignment extends Id {
  assignmentId: number;
  studentId: number;
  filePath?: string;
  statusId: number;
  marks?: number;
  submissionTime?: string;
}

export type LookupMaps = {
  users: Map<number, User>;
  classes: Map<number, SchoolClass>;
  sections: Map<number, Section>;
  years: Map<number, AcademicYear>;
  statuses: Map<number, AssignmentStatus>;
};
