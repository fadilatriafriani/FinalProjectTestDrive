class TestDriveInsert {
  final int visitorId;
  final int dealerCarId;
  final int salesPersonId;
  final DateTime dateTestDrive;
  final String status;
  final String? note;

  TestDriveInsert({
    required this.visitorId,
    required this.dealerCarId,
    required this.salesPersonId,
    required this.dateTestDrive,
    required this.status,
    this.note,
  });

  Map<String, dynamic> toJson() {
    return {
      'VisitorId': visitorId,
      'DealerCarId': dealerCarId,
      'SalesPersonId': salesPersonId,
      'DateTestDrive': dateTestDrive.toIso8601String(),
      'Status': status,
      'Note': note ?? '',
    };
  }
}
