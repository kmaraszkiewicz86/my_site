//
//  mySiteEditorApp.swift
//  mySiteEditor
//
//  Created by Krzysztof Maraszkiewicz on 28/10/2020.
//

import SwiftUI

@main
struct mySiteEditorApp: App {
    var body: some Scene {
        WindowGroup {
            ContentView(loginViewModel: LoginViewModel(tokenServiceProtocol: TokenService()))
        }
    }
}
