//
//  TokenService.swift
//  mySiteEditor
//
//  Created by Krzysztof Maraszkiewicz on 05/11/2020.
//

import Foundation
import Alamofire

protocol TokenServiceProtocol {
    func login(username: String, password: String)
}

class BaseService {
    let baseUrl = "http://localhost:5000/api/"
}

class TokenService : BaseService, TokenServiceProtocol {
    
    private let controllerName = "Token"
    
    func login(username: String, password: String) {
        
        let parameters = ["Username": username, "Password": password]
        
        let headers: HTTPHeaders = [
            .contentType("application/json"),
            .accept("application/json")
        ]
        
        AF.request("\(baseUrl)\(controllerName)",
                   method: .post,
                   parameters: parameters,
                   encoder: URLEncodedFormParameterEncoder(destination: .httpBody),
                   headers: headers).responseJSON { (data) in
                    
                    print(data)
                    
                   }.resume();
    }
    
}
