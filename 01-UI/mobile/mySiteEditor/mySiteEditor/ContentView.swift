//
//  ContentView.swift
//  mySiteEditor
//
//  Created by Krzysztof Maraszkiewicz on 28/10/2020.
//

import SwiftUI

struct ContentView: View {
    
    @ObservedObject var loginViewModel: LoginViewModel
    
    @State private var showAlert = false;
    
    var body: some View {
        VStack {
            VStack(alignment: .leading, spacing: 10.0) {
                
                TextField("Username", text: Binding<String>(
                    get: { self.loginViewModel.username ?? "" },
                    set: { self.loginViewModel.username = $0 }
                ))
                .textFieldStyle(DefaultTextFieldStyle())
                
                
                SecureField("Password", text: Binding<String>(
                    get: { self.loginViewModel.password ?? "" },
                    set: { self.loginViewModel.password = $0 }
                ))
                .textFieldStyle(DefaultTextFieldStyle())
                
                
                HStack(alignment: .top, spacing: 5, content: {
                    Spacer()
                    Button("Login") {
                        self.showAlert = true
                        
                        self.loginViewModel.login()
                    }
                    .alert(isPresented: $showAlert, content: {
                        return Alert(title: Text("Result"), message: Text("User: \(String(describing: self.loginViewModel.username)); Password: \(String(describing: self.loginViewModel.password))"), dismissButton: .cancel(Text("OK")))
                    })
                    .frame(width: 100, height: 50, alignment: .center)
                    .overlay(
                        RoundedRectangle(cornerRadius: 2)
                            .stroke(Color.blue, lineWidth: 1)
                    )
                })
            }
            .padding(EdgeInsets(top: 10, leading: 10, bottom: 0, trailing: 10))
            
            Spacer()
        }
    }
}

struct ContentView_Previews: PreviewProvider {
    static var previews: some View {
        ContentView(loginViewModel: LoginViewModel(tokenServiceProtocol: TokenService()))
    }
}
