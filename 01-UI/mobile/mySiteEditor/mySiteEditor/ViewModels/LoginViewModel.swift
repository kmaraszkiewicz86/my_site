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
    
    private var tokenServiceProtocol: TokenServiceProtocol
    
    init(tokenServiceProtocol: TokenServiceProtocol) {
        self.tokenServiceProtocol = tokenServiceProtocol
    }
    
    func login() {
        self.tokenServiceProtocol.login(username: self.username ?? "", password: self.password ?? "")
    }
}
