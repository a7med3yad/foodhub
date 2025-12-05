import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:shared_preferences/shared_preferences.dart';
import '../models/models.dart';
import '../data/mock_data.dart';

class AppProvider with ChangeNotifier {
  User? _currentUser;
  List<User> _users = [];
  String _currentView = 'restaurants';
  Restaurant? _selectedRestaurant;
  List<CartItem> _cart = [];
  List<Order> _orders = [];
  List<Review> _reviews = [];

  User? get currentUser => _currentUser;
  List<User> get users => _users;
  String get currentView => _currentView;
  Restaurant? get selectedRestaurant => _selectedRestaurant;
  List<CartItem> get cart => _cart;
  List<Order> get orders => _orders;
  List<Review> get reviews => _reviews;

  int get cartItemsCount => _cart.fold(0, (sum, item) => sum + item.quantity);

  AppProvider() {
    _loadData();
  }

  // Load data from SharedPreferences
  Future<void> _loadData() async {
    final prefs = await SharedPreferences.getInstance();

    final userJson = prefs.getString('foodhub-user');
    if (userJson != null) {
      _currentUser = User.fromJson(jsonDecode(userJson));
    }

    final usersJson = prefs.getString('foodhub-users');
    if (usersJson != null) {
      _users = (jsonDecode(usersJson) as List)
          .map((json) => User.fromJson(json))
          .toList();
    }

    final cartJson = prefs.getString('foodhub-cart');
    if (cartJson != null) {
      _cart = (jsonDecode(cartJson) as List)
          .map((json) => CartItem.fromJson(json))
          .toList();
    }

    final ordersJson = prefs.getString('foodhub-orders');
    if (ordersJson != null) {
      _orders = (jsonDecode(ordersJson) as List)
          .map((json) => Order.fromJson(json))
          .toList();
    }

    final reviewsJson = prefs.getString('foodhub-reviews');
    if (reviewsJson != null) {
      _reviews = (jsonDecode(reviewsJson) as List)
          .map((json) => Review.fromJson(json))
          .toList();
    }

    notifyListeners();
  }

  // Save data to SharedPreferences
  Future<void> _saveData() async {
    final prefs = await SharedPreferences.getInstance();

    if (_currentUser != null) {
      await prefs.setString('foodhub-user', jsonEncode(_currentUser!.toJson()));
    } else {
      await prefs.remove('foodhub-user');
    }

    await prefs.setString(
        'foodhub-users', jsonEncode(_users.map((u) => u.toJson()).toList()));
    await prefs.setString(
        'foodhub-cart', jsonEncode(_cart.map((c) => c.toJson()).toList()));
    await prefs.setString('foodhub-orders',
        jsonEncode(_orders.map((o) => o.toJson()).toList()));
    await prefs.setString('foodhub-reviews',
        jsonEncode(_reviews.map((r) => r.toJson()).toList()));
  }

  // Rating functions
  Map<String, dynamic> getRestaurantRating(String restaurantId) {
    final restaurantReviews =
    _reviews.where((r) => r.restaurantId == restaurantId).toList();
    if (restaurantReviews.isEmpty) {
      return {'average': 0.0, 'count': 0};
    }
    final average = restaurantReviews.fold(0, (sum, r) => sum + r.rating) /
        restaurantReviews.length;
    return {'average': average, 'count': restaurantReviews.length};
  }

  Map<String, dynamic> getMenuItemRating(String menuItemId) {
    final itemReviews =
    _reviews.where((r) => r.menuItemId == menuItemId).toList();
    if (itemReviews.isEmpty) {
      return {'average': 0.0, 'count': 0};
    }
    final average =
        itemReviews.fold(0, (sum, r) => sum + r.rating) / itemReviews.length;
    return {'average': average, 'count': itemReviews.length};
  }

  // Auth functions
  Future<bool> signUp(String name, String email, String password) async {
    final existingUser = _users.any((u) => u.email == email);
    if (existingUser) {
      return false;
    }

    final newUser = User(
      id: 'user_${DateTime.now().millisecondsSinceEpoch}',
      name: name,
      email: email,
      password: password,
      role: 'customer',
    );

    _users.add(newUser);
    _currentUser = newUser;
    await _saveData();
    notifyListeners();
    return true;
  }

  Future<String?> login(String email, String password, String role) async {
    // Check demo accounts
    if (email == 'customer@demo.com' &&
        password == 'demo123' &&
        role == 'customer') {
      _currentUser = User(
        id: 'demo-customer',
        name: 'Demo Customer',
        email: email,
        password: password,
        role: 'customer',
      );
      await _saveData();
      notifyListeners();
      return null;
    }

    if (email == 'admin@demo.com' && password == 'demo123' && role == 'admin') {
      _currentUser = User(
        id: 'demo-admin',
        name: 'Restaurant Admin',
        email: email,
        password: password,
        role: 'admin',
      );
      _currentView = 'admin';
      await _saveData();
      notifyListeners();
      return null;
    }

    // Check registered users
    final user = _users.where((u) => u.email == email && u.password == password).firstOrNull;

    if (user != null) {
      if (user.role != role) {
        return 'This account is registered as ${user.role}';
      }

      _currentUser = user;
      if (user.role == 'admin') {
        _currentView = 'admin';
      }
      await _saveData();
      notifyListeners();
      return null;
    } else {
      return 'Invalid email or password';
    }
  }

  Future<void> logout() async {
    _currentUser = null;
    _cart = [];
    _currentView = 'restaurants';
    _selectedRestaurant = null;
    await _saveData();
    notifyListeners();
  }

  // Navigation
  void selectRestaurant(Restaurant restaurant) {
    _selectedRestaurant = restaurant;
    _currentView = 'menu';
    notifyListeners();
  }

  void goToHome() {
    _currentView = 'restaurants';
    _selectedRestaurant = null;
    _cart = [];
    _saveData();
    notifyListeners();
  }

  void goToAdmin() {
    _currentView = 'admin';
    notifyListeners();
  }

  // Cart functions
  void addToCart(MenuItem item) {
    final existingItem = _cart.where((c) => c.menuItem.id == item.id).firstOrNull;

    if (existingItem != null) {
      existingItem.quantity++;
    } else {
      _cart.add(CartItem(menuItem: item, quantity: 1));
    }

    _saveData();
    notifyListeners();
  }

  void updateCartQuantity(String itemId, int quantity) {
    if (quantity == 0) {
      removeFromCart(itemId);
      return;
    }

    final item = _cart.where((c) => c.menuItem.id == itemId).firstOrNull;
    if (item != null) {
      item.quantity = quantity;
      _saveData();
      notifyListeners();
    }
  }

  void removeFromCart(String itemId) {
    _cart.removeWhere((c) => c.menuItem.id == itemId);
    _saveData();
    notifyListeners();
  }

  void clearCart() {
    _cart = [];
    _saveData();
    notifyListeners();
  }

  // Order functions
  Future<Order> placeOrder(String address, String phone, String notes) async {
    if (_selectedRestaurant == null || _currentUser == null) {
      throw Exception('No restaurant selected or user not logged in');
    }

    final subtotal = _cart.fold(0.0, (sum, item) => sum + (item.menuItem.price * item.quantity));
    final total = subtotal + 2.99;

    final newOrder = Order(
      id: 'ORD${DateTime.now().millisecondsSinceEpoch.toString().substring(7).toUpperCase()}',
      userId: _currentUser!.id,
      restaurantId: _selectedRestaurant!.id,
      restaurantName: _selectedRestaurant!.name,
      items: List.from(_cart),
      total: total,
      status: 'preparing',
      address: address,
      phone: phone,
      notes: notes,
      createdAt: DateTime.now(),
    );

    _orders.add(newOrder);
    _cart = [];
    await _saveData();
    notifyListeners();
    return newOrder;
  }

  void updateOrderStatus(String orderId, String status) {
    final order = _orders.where((o) => o.id == orderId).firstOrNull;
    if (order != null) {
      order.status = status;
      _saveData();
      notifyListeners();
    }
  }

  List<Order> getUserOrders() {
    if (_currentUser == null) return [];
    return _orders.where((o) => o.userId == _currentUser!.id).toList();
  }

  // Review functions
  void addReview(String menuItemId, String restaurantId, int rating, String comment) {
    if (_currentUser == null) return;

    final newReview = Review(
      id: 'review_${DateTime.now().millisecondsSinceEpoch}',
      userId: _currentUser!.id,
      userName: _currentUser!.name,
      menuItemId: menuItemId,
      restaurantId: restaurantId,
      rating: rating,
      comment: comment,
      createdAt: DateTime.now(),
    );

    _reviews.add(newReview);
    _saveData();
    notifyListeners();
  }

  List<Review> getMenuItemReviews(String menuItemId) {
    return _reviews.where((r) => r.menuItemId == menuItemId).toList();
  }

  // Get filtered restaurants
  List<Restaurant> getFilteredRestaurants(String query) {
    if (query.isEmpty) return mockRestaurants;

    final lowerQuery = query.toLowerCase();
    return mockRestaurants.where((r) {
      return r.name.toLowerCase().contains(lowerQuery) ||
          r.description.toLowerCase().contains(lowerQuery) ||
          r.categories.any((cat) => cat.toLowerCase().contains(lowerQuery));
    }).toList();
  }

  // Get filtered menu items
  List<MenuItem> getFilteredMenuItems(String category, String query) {
    if (_selectedRestaurant == null) return [];

    var items = mockMenuItems
        .where((item) => item.restaurantId == _selectedRestaurant!.id)
        .toList();

    if (category != 'all') {
      items = items.where((item) => item.category == category).toList();
    }

    if (query.isNotEmpty) {
      final lowerQuery = query.toLowerCase();
      items = items.where((item) {
        return item.name.toLowerCase().contains(lowerQuery) ||
            item.description.toLowerCase().contains(lowerQuery);
      }).toList();
    }

    return items;
  }
}
