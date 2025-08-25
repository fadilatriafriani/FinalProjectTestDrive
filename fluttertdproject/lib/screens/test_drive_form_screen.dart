import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../models/visitor.dart';
import '../models/test_drive.dart';
import '../provider/visitor_provider.dart';
import '../provider/dealer_provider.dart';
import '../provider/dealer_car_provider.dart';
import '../provider/testdrive_provider.dart';
import '../screens/SubmissionSummaryScreen.dart';

class TestDriveFormScreen extends StatefulWidget {
  const TestDriveFormScreen({super.key});

  @override
  State<TestDriveFormScreen> createState() => 
  _TestDriveFormScreenState();
}

class _TestDriveFormScreenState extends State<TestDriveFormScreen> {
  final _formKey = GlobalKey<FormState>();

  // Visitor
  final _nameController = TextEditingController();
  final _phoneController = TextEditingController();
  final _emailController = TextEditingController();
  String _selectedGender = "Male";

  // Dealer & Car
  int? _selectedDealerId;
  int? _selectedDealerCarId;

  // Date & Note
  DateTime? _selectedDate;
  final _noteController = TextEditingController();

  @override
  void initState() {
    super.initState();
    Provider.of<DealerProvider>(context, listen: false).fetchDealers();
  }

  Future<void> _submit() async {
  final dealerProvider = Provider.of<DealerProvider>(context, listen: false); 
  final dealerCarProvider = Provider.of<DealerCarProvider>(context, listen: false);

  if (!_formKey.currentState!.validate() || _selectedDealerCarId == null || _selectedDate == null) return;

  final visitor = Visitor(
    visitorName: _nameController.text,
    gender: _selectedGender == "Male" ? "M" : "F",
    phone: _phoneController.text,
    email: _emailController.text,
    createdDate: DateTime.now(),
  );

  final visitorProvider = Provider.of<VisitorProvider>(context, listen: false); 
    await visitorProvider.createVisitor(visitor); 
  
  final visitorId = visitorProvider.visitor?.visitorId; 
  
  if (visitorId != null) { 
    final testDrive = TestDriveInsert( 
      visitorId: visitorId, 
      dealerCarId: _selectedDealerCarId!, 
      salesPersonId: 1, 
      dateTestDrive: _selectedDate!, 
      status: "Pending", 
      note: _noteController.text, 
    ); 
    
    await Provider.of<TestDriveProvider>(context, listen: false).submitTestDrive(testDrive); 
    
    final dealerName = dealerProvider.dealers.firstWhere((d) => d.dealerId == _selectedDealerId!).dealerName; 
    final carName = dealerCarProvider.cars.firstWhere((c) => c.dealerCarId == _selectedDealerCarId!).modelName; 
    
    Navigator.push( 
      context, 
      MaterialPageRoute( 
        builder: (_) => SubmissionSummaryScreen( 
          name: _nameController.text, 
          gender: _selectedGender, 
          phone: _phoneController.text, 
          email: _emailController.text, 
          dealerName: dealerName, 
          carName: carName, 
          date: _selectedDate!.toLocal().toString().split(' ')[0], 
          note: _noteController.text, 
        ), 
      ), 
    ); 
  } 
}

  @override
  Widget build(BuildContext context) {
    final dealerProvider = Provider.of<DealerProvider>(context);
    final dealerCarProvider = Provider.of<DealerCarProvider>(context);

    return Scaffold(
      appBar: AppBar(
        title: Text("Test Drive Form"),
        backgroundColor: Colors.blue.shade800,
      ),
      body: Padding(
        padding: const EdgeInsets.all(20),
        child: SingleChildScrollView(
          child: Form(
            key: _formKey,
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                // Full Name
                TextFormField(
                  controller: _nameController,
                  decoration: InputDecoration(
                    labelText: "Full Name",
                    border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)),
                    prefixIcon: Icon(Icons.person, color: Colors.blue.shade700),
                  ),
                  validator: (value) => value!.isEmpty ? "Wajib diisi" : null,
                ),

                SizedBox(height: 16),

                // Gender
                DropdownButtonFormField<String>(
                  value: _selectedGender,
                  decoration: InputDecoration(
                    labelText: "Gender",
                    border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)),
                    prefixIcon: Icon(Icons.wc, color: Colors.blue.shade700),
                  ),
                  items: ["Male", "Female"].map((g) {
                    return DropdownMenuItem(value: g, child: Text(g));
                  }).toList(),
                  onChanged: (value) => setState(() => _selectedGender = value!),
                ),

                SizedBox(height: 16),

                // Phone
                TextFormField(
                  controller: _phoneController,
                  keyboardType: TextInputType.phone,
                  decoration: InputDecoration(
                    labelText: "Phone",
                    border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)),
                    prefixIcon: Icon(Icons.phone, color: Colors.blue.shade700),
                  ),
                  validator: (value) => value!.isEmpty ? "Wajib diisi" : null,
                ),

                SizedBox(height: 16),

                // Email
                TextFormField(
                  controller: _emailController,
                  keyboardType: TextInputType.emailAddress,
                  decoration: InputDecoration(
                    labelText: "Email",
                    border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)),
                    prefixIcon: Icon(Icons.email, color: Colors.blue.shade700),
                  ),
                  validator: (value) => value!.isEmpty ? "Wajib diisi" : null,
                ),

                SizedBox(height: 24),

                // Dealer
                DropdownButtonFormField<int>(
                  decoration: InputDecoration(
                    labelText: "Select Dealer",
                    border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)),
                    prefixIcon: Icon(Icons.store, color: Colors.blue.shade700),
                  ),
                  value: _selectedDealerId,
                  items: dealerProvider.dealers.map((dealer) {
                    return DropdownMenuItem(
                      value: dealer.dealerId,
                      child: Text(dealer.dealerName),
                    );
                  }).toList(),
                  onChanged: (value) async {
                    setState(() {
                      _selectedDealerId = value;
                      _selectedDealerCarId = null;
                    });
                    await dealerCarProvider.fetchCarsByDealer(value!);
                  },
                ),

                SizedBox(height: 16),

                // Car
                DropdownButtonFormField<int>(
                  decoration: InputDecoration(
                    labelText: "Select Car",
                    border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)),
                    prefixIcon: Icon(Icons.directions_car, color: Colors.blue.shade700),
                  ),
                  value: _selectedDealerCarId,
                  items: dealerCarProvider.cars.map((car) {
                    return DropdownMenuItem(
                      value: car.dealerCarId,
                      child: Text(car.modelName),
                    );
                  }).toList(),
                  onChanged: (value) => setState(() => _selectedDealerCarId = value),
                  validator: (value) => value == null ? "Wajib pilih mobil" : null,
                ),

                SizedBox(height: 24),

                // Date picker
                InkWell(
                  onTap: () async {
                    DateTime? picked = await showDatePicker(
                      context: context,
                      initialDate: DateTime.now().add(const Duration(days: 1)),
                      firstDate: DateTime.now(),
                      lastDate: DateTime.now().add(const Duration(days: 365)),
                    );
                    if (picked != null) {
                      setState(() {
                        _selectedDate = picked;
                      });
                    }
                  },
                  child: InputDecorator(
                    decoration: InputDecoration(
                      labelText: "Select Test Drive Date",
                      border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)),
                      prefixIcon: Icon(Icons.calendar_today, color: Colors.blue.shade700),
                    ),
                    child: Text(
                      _selectedDate == null
                          ? "Tap to select date"
                          : "${_selectedDate!.toLocal()}".split(' ')[0],
                      style: TextStyle(
                        fontSize: 16,
                        color: _selectedDate == null ? Colors.grey.shade600 : Colors.black87,
                      ),
                    ),
                  ),
                ),

                SizedBox(height: 16),

                // Notes
                TextFormField(
                  controller: _noteController,
                  decoration: InputDecoration(
                    labelText: "Notes (Optional)",
                    border: OutlineInputBorder(borderRadius: BorderRadius.circular(10)),
                    prefixIcon: Icon(Icons.note, color: Colors.blue.shade700),
                  ),
                  maxLines: 3,
                ),

                SizedBox(height: 30),

                SizedBox(
                  width: double.infinity,
                  height: 50,
                  child: ElevatedButton(
                    onPressed: _submit,
                    style: ElevatedButton.styleFrom(
                      backgroundColor: Colors.blue.shade700,
                      shape: RoundedRectangleBorder(
                        borderRadius: BorderRadius.circular(12),
                      ),
                      elevation: 6,
                    ),
                    child: Text(
                      "Submit Test Drive",
                      style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
                    ),
                  ),
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }
}
