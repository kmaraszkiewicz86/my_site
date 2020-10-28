//
//  LoginViewModel.swift
//  mySiteEditor
//
//  Created by Krzysztof Maraszkiewicz on 28/10/2020.
//

import Foundation

class LoginViewModel: ObservableObject {
    
    @Published var username: String? = nil;
    
    @Published var password: String? = nil;
}
